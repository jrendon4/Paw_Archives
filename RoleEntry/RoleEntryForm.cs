using System;
using System.Windows.Forms;

namespace PawHaven.UI.RoleEntry
{
    public partial class RoleEntryForm : Form
    {
        public event EventHandler<string>? RoleSelected;

        public RoleEntryForm() : this(new RoleEntryConfig())
        {
        }

        public RoleEntryForm(RoleEntryConfig config)
        {
            BuildDesign(config ?? throw new ArgumentNullException(nameof(config)));
        }

        protected virtual void OnRoleClicked(string roleKey)
        {
            RoleSelected?.Invoke(this, roleKey);
        }
    }
}
