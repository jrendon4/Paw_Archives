using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI.Admin
{
    public partial class AdminLoginForm : Form
    {
        private readonly SqlAuthRepository _authRepo = new();

        public AdminLoginForm() : this(new AdminLoginConfig())
        {
        }

        public AdminLoginForm(AdminLoginConfig config)
        {
            BuildDesign(config);
        }

        private void OnBackClicked()
        {
            Close();
        }

        private void OnLoginClicked(string email, string password)
        {
            UserSession.SelectedRole = "Admin";
            var user = _authRepo.Login(email, password, "Admin", out string err);
            if (user == null)
            {
                MessageBox.Show(err, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UserSession.CurrentUser = user;
            var main = new MainForm();
            main.FormClosed += (_, _) => Close();
            main.Show();
            Hide();
        }
    }
}