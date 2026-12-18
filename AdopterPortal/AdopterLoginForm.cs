using System;
using System.Windows.Forms;

namespace PawHaven.UI.Auth
{
    public partial class AdopterLoginForm : Form
    {
        public event EventHandler? BackRequested;
        public event EventHandler<(string Email, string Password)>? LoginSubmitted;

        public AdopterLoginForm() : this(new AdopterLoginConfig())
        {
        }

        public AdopterLoginForm(AdopterLoginConfig config)
        {
            BuildDesign(config ?? throw new ArgumentNullException(nameof(config)));
        }

        protected virtual void OnBackClicked()
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnLoginClicked(string email, string password)
        {
            LoginSubmitted?.Invoke(this, (email, password));
        }
    }
}