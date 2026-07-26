using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Seed;

/// <summary>
/// Fusionne les établissements doublons (saisie manuelle) vers les codes canoniques du catalogue national.
/// Corrige notamment Casablanca legacy (ex. code « 123 ») vs CHU_CASA.
/// </summary>
public static class EstablishmentConsolidationBootstrap
{
    public static async Task EnsureAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        var catalogCodes = NationalDemoSeedCatalog.CanonicalEstablishmentCodes;
        var etabs = await db.Etablissements.Where(e => !e.IsDeleted).ToListAsync(ct);
        if (etabs.Count == 0)
        {
            return;
        }

        var canonicalByCode = etabs
            .Where(e => catalogCodes.Contains(e.Code))
            .GroupBy(e => e.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var merged = 0;
        foreach (var legacy in etabs.Where(e => !catalogCodes.Contains(e.Code)).ToList())
        {
            var canonical = ResolveCanonicalForLegacy(legacy, canonicalByCode, etabs);
            if (canonical is null || canonical.Id == legacy.Id)
            {
                continue;
            }

            try
            {
                await MergeEstablishmentAsync(db, legacy.Id, canonical.Id, ct);
                legacy.IsDeleted = true;
                legacy.IsActive = false;
                legacy.DeletedAt = DateTime.UtcNow;
                await db.SaveChangesAsync(ct);
                merged++;
                logger.LogInformation(
                    "[ETAB_CONSOLIDATE] merged legacy #{LegacyId} ({LegacyCode}) -> #{CanonicalId} ({CanonicalCode})",
                    legacy.Id,
                    legacy.Code,
                    canonical.Id,
                    canonical.Code);
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "[ETAB_CONSOLIDATE] partial merge legacy #{LegacyId} -> #{CanonicalId}: {Message}",
                    legacy.Id,
                    canonical.Id,
                    ex.Message);

                try
                {
                    await ReassignCriticalTransferDataAsync(db, legacy.Id, canonical.Id, ct);
                    legacy.IsDeleted = true;
                    legacy.IsActive = false;
                    legacy.DeletedAt = DateTime.UtcNow;
                    await db.SaveChangesAsync(ct);
                    logger.LogInformation(
                        "[ETAB_CONSOLIDATE] transfer data reassigned legacy #{LegacyId} -> #{CanonicalId}",
                        legacy.Id,
                        canonical.Id);
                }
                catch (Exception ex2)
                {
                    logger.LogWarning(
                        ex2,
                        "[ETAB_CONSOLIDATE] could not finalize legacy #{LegacyId}: {Message}",
                        legacy.Id,
                        ex2.Message);
                }
            }
            finally
            {
                db.ChangeTracker.Clear();
            }
        }

        if (merged > 0)
        {
            logger.LogInformation("[ETAB_CONSOLIDATE] {Count} duplicate establishment(s) consolidated", merged);
        }
    }

    private static Etablissement? ResolveCanonicalForLegacy(
        Etablissement legacy,
        IReadOnlyDictionary<string, Etablissement> canonicalByCode,
        IReadOnlyList<Etablissement> all)
    {
        if (string.Equals(legacy.City, "Casablanca", StringComparison.OrdinalIgnoreCase)
            && canonicalByCode.TryGetValue("CHU_CASA", out var casa))
        {
            return casa;
        }

        var city = NormalizeCity(legacy.City);
        if (city.Length == 0)
        {
            return null;
        }

        var cityMatches = all
            .Where(e => catalogCodesContains(e.Code)
                        && string.Equals(NormalizeCity(e.City), city, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (cityMatches.Count == 1)
        {
            return cityMatches[0];
        }

        if (cityMatches.Count > 1)
        {
            var nameHint = (legacy.Name ?? string.Empty).ToUpperInvariant();
            return cityMatches.FirstOrDefault(c =>
                       nameHint.Contains("CHU", StringComparison.OrdinalIgnoreCase)
                       && c.Code.StartsWith("CHU_", StringComparison.OrdinalIgnoreCase))
                   ?? cityMatches.FirstOrDefault(c =>
                       nameHint.Contains("HP", StringComparison.OrdinalIgnoreCase)
                       && c.Code.StartsWith("HP_", StringComparison.OrdinalIgnoreCase))
                   ?? cityMatches[0];
        }

        return null;
    }

    private static bool catalogCodesContains(string code) =>
        NationalDemoSeedCatalog.CanonicalEstablishmentCodes.Contains(code);

    private static string NormalizeCity(string? city) => (city ?? string.Empty).Trim();

    private static async Task MergeEstablishmentAsync(
        ApplicationDbContext db,
        int fromId,
        int toId,
        CancellationToken ct)
    {
        await ReassignCriticalTransferDataAsync(db, fromId, toId, ct);

        await db.Users.Where(u => u.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.EtablissementId, toId), ct);

        await MergePatientsAsync(db, fromId, toId, ct);

        await db.PatientAdmissions.Where(a => a.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.EtablissementId, toId), ct);

        await db.HospitalStays.Where(s => s.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.EtablissementId, toId), ct);

        await MergeConflictingPrestationsAsync(db, fromId, toId, ct);
        await db.PrestationCatalogs.Where(p => p.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.EtablissementId, toId), ct);

        await db.Vehicles.Where(v => v.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.EtablissementId, toId), ct);

        await db.Factures.Where(f => f.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.EtablissementId, toId), ct);

        await db.RegieVersements.Where(r => r.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.EtablissementId, toId), ct);

        await db.EncaissementTransfers.Where(e => e.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.EtablissementId, toId), ct);

        await db.AdmissionAdvances.Where(a => a.EtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.EtablissementId, toId), ct);

        await MergeEstablishmentSharesAsync(db, fromId, toId, ct);
    }

    private static async Task ReassignCriticalTransferDataAsync(
        ApplicationDbContext db,
        int fromId,
        int toId,
        CancellationToken ct)
    {
        await db.PatientInterEtabTransfers.Where(t => t.OriginEtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.OriginEtablissementId, toId), ct);

        await db.PatientInterEtabTransfers.Where(t => t.DestinationEtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.DestinationEtablissementId, toId), ct);

        await db.EtablissementNotifications.Where(n => n.DestinationEtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.DestinationEtablissementId, toId), ct);

        await db.EtablissementNotifications.Where(n => n.OriginEtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.OriginEtablissementId, toId), ct);

        await db.VehicleMissions.Where(m => m.OriginEtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.OriginEtablissementId, toId), ct);

        await db.VehicleMissions.Where(m => m.DestinationEtablissementId == fromId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.DestinationEtablissementId, toId), ct);
    }

    private static async Task MergePatientsAsync(
        ApplicationDbContext db,
        int fromId,
        int toId,
        CancellationToken ct)
    {
        var legacyPatients = await db.Patients.Where(p => p.EtablissementId == fromId).ToListAsync(ct);
        foreach (var patient in legacyPatients)
        {
            var cinConflict = !string.IsNullOrWhiteSpace(patient.Cin)
                && await db.Patients.AnyAsync(
                    p => p.EtablissementId == toId && p.Cin == patient.Cin && p.Id != patient.Id,
                    ct);
            if (cinConflict)
            {
                if (!await db.PatientEstablishmentShares.AnyAsync(
                        s => s.PatientId == patient.Id && s.EtablissementId == toId,
                        ct))
                {
                    db.PatientEstablishmentShares.Add(new PatientEstablishmentShare
                    {
                        PatientId = patient.Id,
                        EtablissementId = toId,
                        LinkedAt = DateTime.UtcNow,
                    });
                }
            }
            else
            {
                patient.EtablissementId = toId;
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task MergeConflictingPrestationsAsync(
        ApplicationDbContext db,
        int fromId,
        int toId,
        CancellationToken ct)
    {
        var legacyPrestations = await db.PrestationCatalogs
            .Where(p => p.EtablissementId == fromId)
            .ToListAsync(ct);

        if (legacyPrestations.Count == 0)
        {
            return;
        }

        var targetByCode = await db.PrestationCatalogs
            .Where(p => p.EtablissementId == toId)
            .ToDictionaryAsync(p => p.Code, p => p.Id, StringComparer.OrdinalIgnoreCase, ct);

        foreach (var legacy in legacyPrestations)
        {
            if (!targetByCode.TryGetValue(legacy.Code, out var targetId))
            {
                continue;
            }

            await db.AdmissionPrestations
                .Where(ap => ap.PrestationCatalogId == legacy.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(ap => ap.PrestationCatalogId, targetId), ct);

            db.PrestationCatalogs.Remove(legacy);
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task MergeEstablishmentSharesAsync(
        ApplicationDbContext db,
        int fromId,
        int toId,
        CancellationToken ct)
    {
        var legacyShares = await db.PatientEstablishmentShares
            .Where(s => s.EtablissementId == fromId)
            .ToListAsync(ct);

        foreach (var share in legacyShares)
        {
            var exists = await db.PatientEstablishmentShares.AnyAsync(
                s => s.PatientId == share.PatientId && s.EtablissementId == toId,
                ct);
            if (exists)
            {
                db.PatientEstablishmentShares.Remove(share);
            }
            else
            {
                share.EtablissementId = toId;
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(ct);
        }
    }
}
