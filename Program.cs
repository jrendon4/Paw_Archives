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
        // Open your Adopter login form
        new AuthForm().Show();
    }
    else if (roleKey == "AdminStaff")
    {
        // Open your Admin/Staff login form
        new AuthForm().Show();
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
