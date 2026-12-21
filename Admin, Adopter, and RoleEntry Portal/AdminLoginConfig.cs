using System.Drawing;

namespace PawHaven.UI.Admin
{
    public class AdminLoginTheme
    {
        public Color OlivePrimary { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color OliveDarkBadge { get; set; } = ColorTranslator.FromHtml("#646B4B");
        public Color AmberAccent { get; set; } = ColorTranslator.FromHtml("#F59E0B");
        public Color AmberBorder { get; set; } = ColorTranslator.FromHtml("#F2D29B");
        public Color CreamBackground { get; set; } = ColorTranslator.FromHtml("#FCFBF7");
        public Color InputFill { get; set; } = ColorTranslator.FromHtml("#F3F0EA");
        public Color InputBorder { get; set; } = ColorTranslator.FromHtml("#E2DDD3");
        public Color CardSurface { get; set; } = Color.White;
        public Color TextDark { get; set; } = ColorTranslator.FromHtml("#4A4F3A");
        public Color TextMuted { get; set; } = ColorTranslator.FromHtml("#6E6E6E");
        public Color DotOlive { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color DotAmber { get; set; } = ColorTranslator.FromHtml("#E6B33E");
    }

    public class AdminLoginConfig
    {
        public string WindowTitle { get; set; } = "PawHaven - Admin Portal";
        public string AppTitle { get; set; } = "PawHaven";
        public string BrandPartOne { get; set; } = "Paw";
        public string BrandPartTwo { get; set; } = "Haven";
        public string BackButtonText { get; set; } = "← Back to Role Entry";
        public string ShelterBadgeText { get; set; } = "✦ Tagum City Animal Shelter";

        public string WelcomeTitle { get; set; } = "Welcome Back to\nPawHaven";
        public string WelcomeSubtitle { get; set; } =
            "Sign in to manage animal records, adopter directory, and transactions.";
        public string RoleLabel { get; set; } = "ACCOUNT ROLE";
        public string RoleChipText { get; set; } = "Admin/Shelter Staff";
        public string EmailLabel { get; set; } = "Email Address";
        public string PasswordLabel { get; set; } = "Password";
        public string LoginPillText { get; set; } = "Login";
        public string LoginButtonText { get; set; } = "Login to PawHaven  →";

        // Default credentials for quick testing
        public string DefaultEmail { get; set; } = "admin@pawhaven.ph";
        public string DefaultPassword { get; set; } = "pawhaven2026";

        // Image paths
        public string LogoImagePath { get; set; } = "Assets/pawhaven_logo.png";
        public string PetsImagePath { get; set; } = "Assets/pets_cutout.png";

        public AdminLoginTheme Theme { get; set; } = new AdminLoginTheme();
    }
}