using Microsoft.EntityFrameworkCore;
using SIH_ENOVA_PFE.Data;
using SIH_ENOVA_PFE.Models;
using SIH_ENOVA_PFE.Services.Seed;

namespace SIH_ENOVA_PFE.Services.Prestations;

/// <summary>Assure le catalogue de prestations par établissement / service (idempotent).</summary>
public static class PrestationCatalogBootstrap
{
    public static async Task<int> EnsureAllEstablishmentsAsync(ApplicationDbContext db, CancellationToken ct = default)
    {
        var etabs = await db.Etablissements.AsNoTracking()
            .Where(e => e.IsActive && !e.IsDeleted)
            .Select(e => new { e.Id, e.Code })
            .ToListAsync(ct);

        var serviceMap = await db.ServiceHospitals.AsNoTracking()
            .ToDictionaryAsync(s => s.Name.Trim(), s => s.Id, StringComparer.OrdinalIgnoreCase, ct);

        var total = 0;
        foreach (var etab in etabs)
        {
            if (string.IsNullOrWhiteSpace(etab.Code))
            {
                continue;
            }

            total += await EnsureEstablishmentCatalogAsync(db, etab.Id, etab.Code, serviceMap, ct);
        }

        if (total > 0)
        {
            await db.SaveChangesAsync(ct);
        }

        return total;
    }

    public static async Task<int> EnsureEstablishmentCatalogAsync(
        ApplicationDbContext db,
        int etabId,
        string etabCode,
        IReadOnlyDictionary<string, int>? serviceMap = null,
        CancellationToken ct = default)
    {
        serviceMap ??= await db.ServiceHospitals.AsNoTracking()
            .ToDictionaryAsync(s => s.Name.Trim(), s => s.Id, StringComparer.OrdinalIgnoreCase, ct);

        var added = 0;
        foreach (var tpl in NationalDemoSeedCatalog.PrestationTemplates)
        {
            var code = $"{tpl.Code}-{etabCode}";
            if (await db.PrestationCatalogs.AnyAsync(
                    p => p.EtablissementId == etabId && p.Code == code, ct))
            {
                continue;
            }

            var serviceId = ResolveServiceId(serviceMap, tpl.ServiceName);
            db.PrestationCatalogs.Add(new PrestationCatalog
            {
                EtablissementId = etabId,
                ServiceHospitalId = serviceId,
                Code = code,
                Label = tpl.Label,
                UnitPrice = tpl.Price,
                IsActive = true,
            });
            added++;
        }

        added += await EnsureNgapCatalogAsync(db, etabId, serviceMap, ct);
        return added;
    }

    /// <summary>Actes NGAP (codes B / T / C) par établissement — idempotent.</summary>
    public static async Task<int> EnsureNgapCatalogAsync(
        ApplicationDbContext db,
        int etabId,
        IReadOnlyDictionary<string, int>? serviceMap = null,
        CancellationToken ct = default)
    {
        serviceMap ??= await db.ServiceHospitals.AsNoTracking()
            .ToDictionaryAsync(s => s.Name.Trim(), s => s.Id, StringComparer.OrdinalIgnoreCase, ct);

        var added = 0;
        foreach (var act in NgapActCatalog.Acts)
        {
            if (await db.PrestationCatalogs.AnyAsync(
                    p => p.EtablissementId == etabId && p.Code == act.Code, ct))
            {
                continue;
            }

            db.PrestationCatalogs.Add(new PrestationCatalog
            {
                EtablissementId = etabId,
                ServiceHospitalId = ResolveServiceId(serviceMap, act.ServiceName),
                Code = act.Code,
                Label = act.Label,
                UnitPrice = act.Price,
                IsActive = true,
            });
            added++;
        }

        return added;
    }

    /// <summary>Au moins une prestation active pour le couple établissement + service d'admission.</summary>
    public static async Task EnsureServiceCatalogAsync(
        ApplicationDbContext db,
        int etabId,
        string etabCode,
        int serviceHospitalId,
        CancellationToken ct = default)
    {
        var hasAny = await db.PrestationCatalogs.AnyAsync(
            p => p.EtablissementId == etabId && p.ServiceHospitalId == serviceHospitalId && p.IsActive,
            ct);
        if (hasAny)
        {
            return;
        }

        var serviceName = await db.ServiceHospitals.AsNoTracking()
            .Where(s => s.Id == serviceHospitalId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(ct) ?? "Médecine";

        var serviceMap = await db.ServiceHospitals.AsNoTracking()
            .ToDictionaryAsync(s => s.Name.Trim(), s => s.Id, StringComparer.OrdinalIgnoreCase, ct);

        var tpl = NationalDemoSeedCatalog.PrestationTemplates
            .FirstOrDefault(t => string.Equals(t.ServiceName, serviceName, StringComparison.OrdinalIgnoreCase));

        var baseCode = string.IsNullOrEmpty(tpl.Code) ? "ACTE-SVC" : tpl.Code;
        var label = string.IsNullOrEmpty(tpl.Label) ? $"Acte — {serviceName}" : tpl.Label;
        var price = tpl.Price > 0 ? tpl.Price : 200m;

        var code = $"{baseCode}-{etabCode}";
        if (!await db.PrestationCatalogs.AnyAsync(p => p.EtablissementId == etabId && p.Code == code, ct))
        {
            db.PrestationCatalogs.Add(new PrestationCatalog
            {
                EtablissementId = etabId,
                ServiceHospitalId = serviceHospitalId,
                Code = code,
                Label = label,
                UnitPrice = price,
                IsActive = true,
            });
            await db.SaveChangesAsync(ct);
        }
    }

    private static int ResolveServiceId(IReadOnlyDictionary<string, int> serviceMap, string serviceName)
    {
        if (serviceMap.TryGetValue(serviceName, out var id))
        {
            return id;
        }

        return serviceMap.GetValueOrDefault("Médecine", serviceMap.Values.First());
    }
}
