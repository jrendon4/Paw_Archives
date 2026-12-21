using System;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI.Auth
{
    public partial class AdopterLoginForm : Form
    {
        public event EventHandler? BackRequested;

        public AdopterLoginForm() : this(new AdopterLoginConfig())
        {
        }

        public AdopterLoginForm(AdopterLoginConfig config)
        {
            BuildDesign(config);
        }

        private void OnBackClicked()
        {
            if (BackRequested != null)
            {
                BackRequested.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Close();
            }
        }

        private void OnLoginClicked(string email, string password)
        {
            UserSession.SelectedRole = "Adopter";
            var user = _authRepo.Login(email, password, "Adopter", out string err);
            if (user == null)
            {
                MessageBox.Show(err, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UserSession.CurrentUser = user;
            OpenAdopterBrowse();
        }

        private void OnSignUpClicked(string firstName, string lastName, string email, string contact, string address, string password)
        {
            UserSession.SelectedRole = "Adopter";
            bool ok = _authRepo.RegisterAdopter(firstName, lastName, email, contact, address, password, out string err);
            if (!ok)
            {
                MessageBox.Show(err, "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = _authRepo.Login(email, password, "Adopter", out _);
            UserSession.CurrentUser = user;
            MessageBox.Show("Account created successfully! Welcome to PawHaven.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OpenAdopterBrowse();
        }

        private void OpenAdopterBrowse()
        {
            var browse = new PawHaven.UI.AdopterPortal.AdopterBrowseForm();
            browse.FormClosed += (_, _) =>
            {
                if (browse.DidLogOut)
                {
                    OnBackClicked();
                }
                else
                {
                    Close();
                }
            };
            browse.Show();
            Hide();
        }
    }
}