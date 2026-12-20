using PawHaven.UI;
using PawHaven.UI.RoleEntry;
using PawHaven.UI.Auth;
namespace PawHaven;

static class Program
{
    [STAThread]
    static void Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();
           var roleEntry = new RoleEntryForm(new RoleEntryConfig());
roleEntry.RoleSelected += (sender, roleKey) =>
{
if (roleKey == "Adopter")
{
    var adopterLogin = new PawHaven.UI.Auth.AdopterLoginForm();
    adopterLogin.BackRequested += (s, e) => { adopterLogin.Close(); roleEntry.Show(); };
    roleEntry.Hide();
    adopterLogin.Show();
}
else if (roleKey == "AdminStaff")
{
    var adminLogin = new PawHaven.UI.Admin.AdminLoginForm();
    adminLogin.FormClosed += (s, e) => roleEntry.Show();
    roleEntry.Hide();
    adminLogin.Show();
}
};
Application.Run(roleEntry);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "PawHaven error");
        }
    }
}
