using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI.AdopterPortal
{
    public partial class AdopterBrowseForm : Form
    {
        private readonly ShelterManager _manager = new();
        private bool _loggedOut;

        // Filter state
        private string _speciesFilter = "All";
        private string _searchText = "";
        private bool _availableOnly = false;
        private bool _showingRequests = false;

        public bool DidLogOut => _loggedOut;

        public AdopterBrowseForm()
        {
            BuildDesign();
            ShowGalleryView();
        }

        private List<Adoption> GetAdoptionsForCurrentUser()
        {
            var all = _manager.GetAllAdoptions();
            var current = UserSession.CurrentUser;
            if (current == null) return new List<Adoption>();

            string fullName = current.FullName.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
                return new List<Adoption>();

            return all.Where(trx =>
                string.Equals(trx.AdopterName.Trim(), fullName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void LogoutToHome()
        {
            var confirm = MessageBox.Show(
                "Do you want to log out and return to the home page?",
                "Log Out — PawHaven",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _loggedOut = true;
            UserSession.Clear();
            Close();
        }

        private static string FormatAnimalAge(Animal pet, bool shortForm = false)
        {
            if (string.Equals(pet.AgeUnit, "Months", StringComparison.OrdinalIgnoreCase))
            {
                string label = shortForm ? (pet.Age == 1 ? "mo" : "mos") : (pet.Age == 1 ? "month" : "months");
                return $"{pet.Age} {label}";
            }

            string yrLabel = shortForm ? (pet.Age == 1 ? "yr" : "yrs") : (pet.Age == 1 ? "year" : "years");
            return $"{pet.Age} {yrLabel}";
        }

        private void ShowGalleryView()
        {
            _showingRequests = false;
            RenderGallery();
        }

        private void ShowRequestsView()
        {
            _showingRequests = true;
            RenderRequests();
        }

        private void ShowAdoptionApplication(Animal? preselected)
        {
            RenderAdoptionForm(preselected);
        }

        private static Bitmap? TryLoadPetBitmap(string? photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath) || !File.Exists(photoPath))
                return null;

            try
            {
                using var stream = File.OpenRead(photoPath);
                using var img = Image.FromStream(stream);
                return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }

        private static Bitmap CropToCover(Bitmap source, int targetWidth, int targetHeight)
        {
            var result = new Bitmap(targetWidth, targetHeight);
            using var g = Graphics.FromImage(result);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float scale = Math.Max((float)targetWidth / source.Width, (float)targetHeight / source.Height);
            float scaledW = source.Width * scale;
            float scaledH = source.Height * scale;
            float offsetX = (targetWidth - scaledW) / 2f;
            float offsetY = (targetHeight - scaledH) / 2f;

            g.DrawImage(source, offsetX, offsetY, scaledW, scaledH);
            return result;
        }
    }
}