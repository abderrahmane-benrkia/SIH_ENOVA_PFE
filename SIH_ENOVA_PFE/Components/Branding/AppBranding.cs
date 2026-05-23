namespace SIH_ENOVA_PFE.Components.Branding;



/// <summary>Identité visuelle nationale eSanté Maroc — configuration centralisée.</summary>

public static class AppBranding

{

    public const string AppName = "eSanté Maroc";

    public const string AppNamePrimary = "eSanté";

    public const string AppNameSecondary = "Maroc";

    public const string TaglineFr = "Système d'information hospitalier national";

    public const string TaglineEn = "Plateforme hospitalière unifiée et sécurisée";

    public const string FooterLine = "eSanté Maroc — interopérabilité nationale";

    public const string Copyright = "© eSanté Maroc";



    public const string ColorPrimary = "#2563eb";

    public const string ColorSecondary = "#0ea5e9";

    public const string ColorAccent = "#06b6d4";

    public const string ColorNavy = "#0f172a";

    public const string ColorMuted = "#64748b";



    public const string GradientCss = "linear-gradient(135deg, #2563eb 0%, #0ea5e9 52%, #06b6d4 100%)";



    /// <summary>Logo SVG fond transparent — fond clair / cartes / login.</summary>

    public const string LogoMainSvg = "images/brand/esante-maroc-logo.svg";



    /// <summary>Logo SVG fond transparent — sidebars sombres.</summary>

    public const string LogoOnDarkSvg = "images/brand/esante-maroc-logo-white.svg";



    /// <summary>Symbole seul (favicon, badges compacts).</summary>

    public const string LogoIconSvg = "images/brand/esante-maroc-icon.svg";



    /// <summary>Version large page de connexion.</summary>

    public const string LogoLoginSvg = "images/brand/esante-maroc-login.svg";



    /// <summary>Alias historique — ne plus utiliser le PNG opaque en UI.</summary>

    public const string Logo = LogoMainSvg;



    public static string ResolveLogoPath(AppLogoFormat format, AppLogoVariant variant) =>

        (format, variant) switch

        {

            (AppLogoFormat.Icon, _) => LogoIconSvg,

            (AppLogoFormat.Login, _) => LogoLoginSvg,

            (_, AppLogoVariant.OnDark) => LogoOnDarkSvg,

            _ => LogoMainSvg,

        };



    public static double GetLogoAspectRatio(AppLogoFormat format, AppLogoVariant variant) =>

        (format, variant) switch

        {

            (AppLogoFormat.Icon, _) => 1,

            (AppLogoFormat.Login, _) => 4.5,

            (_, AppLogoVariant.OnDark) => 240.0 / 52.0,

            _ => 5.0,

        };



    public static int GetLogoWidth(AppLogoSize size) => size switch

    {

        AppLogoSize.Icon => 48,

        AppLogoSize.Sm => 120,

        AppLogoSize.Md => 160,

        AppLogoSize.Sidebar => 168,

        AppLogoSize.Lg => 200,

        AppLogoSize.Hero => 300,

        _ => 160,

    };

}

