using System.Drawing;

namespace PawHaven.UI.Auth
{
    public class AdopterLoginTheme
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

    public class AdopterLoginConfig
    {
        public string WindowTitle { get; set; } = "PawHaven - Adopter Portal";
        public string AppTitle { get; set; } = "PawHaven";
        public string BrandPartOne { get; set; } = "Paw";
        public string BrandPartTwo { get; set; } = "Haven";
        public string BackButtonText { get; set; } = "← Back to Role Entry";
        public string ShelterBadgeText { get; set; } = "✦ Tagum City Animal Shelter";

        // Login mode strings
        public string WelcomeTitle { get; set; } = "Welcome Back to\nPawHaven";
        public string WelcomeSubtitle { get; set; } =
            "Sign in to track your adoption applications.";
        public string RoleLabel { get; set; } = "ACCOUNT ROLE";
        public string RoleChipText { get; set; } = "♡ Adopter";
        public string EmailLabel { get; set; } = "Email Address";
        public string PasswordLabel { get; set; } = "Password";
        public string LoginPillText { get; set; } = "Login";
        public string LoginButtonText { get; set; } = "Login to PawHaven  →";

        // Sign Up mode strings
        public string SignUpWelcomeTitle { get; set; } = "Join Our Rescue\nCommunity";
        public string SignUpWelcomeSubtitle { get; set; } =
            "Create an adopter account to help connect with rescued dogs and cats with loving families";
        public string SignUpPillText { get; set; } = "Sign Up";
        public string SignUpButtonText { get; set; } = "Create Account & Continue  →";
        public string FirstNameLabel { get; set; } = "First Name";
        public string FirstNamePlaceholder { get; set; } = "e.g. Milo";
        public string LastNameLabel { get; set; } = "Last Name";
        public string LastNamePlaceholder { get; set; } = "e.g. Everyday";
        public string ContactLabel { get; set; } = "Contact Number";
        public string ContactPlaceholder { get; set; } = "09XX-XXX-XXXX";
        public string GenderLabel { get; set; } = "Gender";
        public string AddressLabel { get; set; } = "City/Address";
        public string AddressPlaceholder { get; set; } = "Tagum";

        // Image paths
        public string LogoImagePath { get; set; } = "Assets/pawhaven_logo.png";
        public string PetsImagePath { get; set; } = "Assets/pets_cutout.png";

        public AdopterLoginTheme Theme { get; set; } = new AdopterLoginTheme();
    }
}