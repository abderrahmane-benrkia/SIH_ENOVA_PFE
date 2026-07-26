using SIH_ENOVA_PFE.Models;

namespace SIH_ENOVA_PFE.Services.Patients;

public static class PatientIdentityRules
{
    public static string? NormalizeCin(string? cin)
    {
        var t = cin?.Trim();
        return string.IsNullOrWhiteSpace(t) ? null : t;
    }

    public static string? NormalizeReference(string? reference)
    {
        var t = reference?.Trim();
        return string.IsNullOrWhiteSpace(t) ? null : t;
    }

    public static string? ValidateForm(PatientFormModel model)
    {
        var type = PatientIdentityTypes.Normalize(model.IdentityType);

        switch (type)
        {
            case PatientIdentityTypes.CinMarocaine:
                if (NormalizeCin(model.Cin) is null)
                {
                    return "La CIN est obligatoire pour ce type d'identité.";
                }

                break;

            case PatientIdentityTypes.Passport:
                if (NormalizeReference(model.IdentityReference) is null)
                {
                    return "Le numéro de passeport ou pièce étrangère est obligatoire.";
                }

                break;

            case PatientIdentityTypes.TutorCin:
                if (NormalizeReference(model.IdentityReference) is null)
                {
                    return "La CIN du tuteur est obligatoire pour un mineur sans CIN.";
                }

                break;

            case PatientIdentityTypes.ProvisionalEmergency:
                break;
        }

        return null;
    }

    public static void ApplyToEntity(PatientFormModel model, Patient entity)
    {
        var type = PatientIdentityTypes.Normalize(model.IdentityType);
        entity.IdentityType = type;

        switch (type)
        {
            case PatientIdentityTypes.CinMarocaine:
                entity.Cin = NormalizeCin(model.Cin);
                entity.IdentityReference = null;
                break;

            case PatientIdentityTypes.Passport:
                entity.Cin = null;
                entity.IdentityReference = NormalizeReference(model.IdentityReference);
                break;

            case PatientIdentityTypes.TutorCin:
                entity.Cin = null;
                entity.IdentityReference = NormalizeReference(model.IdentityReference);
                break;

            case PatientIdentityTypes.ProvisionalEmergency:
                entity.Cin = null;
                entity.IdentityReference = null;
                break;
        }
    }

    public static string FormatDisplay(Patient patient) =>
        FormatDisplay(patient.IdentityType, patient.Cin, patient.IdentityReference, patient.Ipp);

    public static string FormatDisplay(string? identityType, string? cin, string? identityReference, string? ipp)
    {
        var type = PatientIdentityTypes.Normalize(identityType);

        return type switch
        {
            PatientIdentityTypes.CinMarocaine => NormalizeCin(cin) ?? "—",
            PatientIdentityTypes.Passport =>
                NormalizeReference(identityReference) is { } pass ? $"Passeport {pass}" : "—",
            PatientIdentityTypes.TutorCin =>
                NormalizeReference(identityReference) is { } tutor ? $"CIN tuteur {tutor}" : "—",
            PatientIdentityTypes.ProvisionalEmergency =>
                !string.IsNullOrWhiteSpace(ipp) ? $"Provisoire · IPP {ipp}" : "Identité provisoire (urgence)",
            _ => NormalizeCin(cin) ?? NormalizeReference(identityReference) ?? "—",
        };
    }

    public static string FormatDocumentLine(Patient patient)
    {
        var display = FormatDisplay(patient);
        return display == "—" ? "Identité : non renseignée" : display;
    }

    public static string ResolveCinSnapshot(Patient? patient)
    {
        if (patient is null)
        {
            return "—";
        }

        var type = PatientIdentityTypes.Normalize(patient.IdentityType);
        if (type == PatientIdentityTypes.CinMarocaine)
        {
            return NormalizeCin(patient.Cin) ?? "—";
        }

        return FormatDisplay(patient);
    }
}
