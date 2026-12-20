using System.Collections.Generic;
using System.Drawing;

namespace PawHaven.UI.RoleEntry
{
    public class RoleEntryTheme
    {
        public Color OlivePrimary { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color AmberAccent { get; set; } = ColorTranslator.FromHtml("#F59E0B");
        public Color AmberBorder { get; set; } = ColorTranslator.FromHtml("#F2D29B");
        public Color CreamBackground { get; set; } = ColorTranslator.FromHtml("#FCFBF7");
        public Color CreamCardFill { get; set; } = ColorTranslator.FromHtml("#FAF6EE");
        public Color CardSurface { get; set; } = Color.White;
        public Color TextPrimary { get; set; } = ColorTranslator.FromHtml("#5A6143");
        public Color TextMuted { get; set; } = ColorTranslator.FromHtml("#6E6E6E");
        public Color DotOlive { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color DotAmber { get; set; } = ColorTranslator.FromHtml("#E6B33E");
    }

    public class PortalRoleItem
    {
        public string RoleKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActionText { get; set; } = string.Empty;
        public bool IsDarkStyle { get; set; }
        public string IconImagePath { get; set; } = string.Empty;
    }

    public class RoleEntryConfig
    {
        public string AppTitle { get; set; } = "PawHaven";
        public string BrandPartOne { get; set; } = "Paw";
        public string BrandPartTwo { get; set; } = "Haven";
        public string Tagline { get; set; } = "Where Every Paw Finds A Home";
        public string BadgeText { get; set; } = "ANIMAL SHELTER MANAGEMENT SYSTEM";
        public string WelcomeTitle { get; set; } = "Welcome to PawHaven";
        public string WelcomeSubtitle { get; set; } =
            "Centralized rescue tracking, animal profile care, and seamless pet adoption management. Select your portal role to continue.";

        // Replace with your relative asset paths or load from Properties.Resources
        public string LogoImagePath { get; set; } = "Assets/pawhaven_logo.png";
        public string PetsBannerImagePath { get; set; } = "Assets/pets_cutout.png";

        public RoleEntryTheme Theme { get; set; } = new RoleEntryTheme();

        public List<PortalRoleItem> Portals { get; set; } = new List<PortalRoleItem>
        {
            new PortalRoleItem
            {
                RoleKey = "Adopter",
                Title = "Adopter Portal",
                Description = "Browse rescued dogs & cats, check health notes, and adoption application.",
                ActionText = "Enter as Adopter  →",
                IsDarkStyle = false,
                IconImagePath = "Assets/icon_heart.png"
            },
            new PortalRoleItem
            {
                RoleKey = "AdminStaff",
                Title = "Admin/Shelter Staff",
                Description = "Manage animal records, update statuses, and approve adoptions.",
                ActionText = "Enter as Admin/Shelter Staff  →",
                IsDarkStyle = true,
                IconImagePath = "Assets/icon_shield.png"
            }
        };
    }
}
