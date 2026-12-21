using System.Drawing;
using System.Windows.Forms;

namespace PawHaven;

public static class Feedback
{
    // Ask BEFORE an action. Returns true only if the user clicks Yes.
    public static bool Confirm(string message, string title, bool danger = false) =>
        MessageBox.Show(message, title, MessageBoxButtons.YesNo,
            danger ? MessageBoxIcon.Warning : MessageBoxIcon.Question,
            // Risky actions start on "No", so pressing Enter by accident is safe.
            danger ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1)
        == DialogResult.Yes;

    // Tell the user AFTER an action. Closes by itself.
    public static void Success(Form owner, string message) => new Toast(owner, message).Show(owner);

    private sealed class Toast : Form
    {
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 2500 };

        protected override bool ShowWithoutActivation => true;

        public Toast(Form owner, string message)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            Size = new Size(340, 56);
            BackColor = ColorTranslator.FromHtml("#737955"); // your Olive

            var label = new Label
            {
                Text = "✓  " + message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 12, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            Controls.Add(label);

            var area = owner.RectangleToScreen(owner.ClientRectangle);
            Location = new Point(area.Right - Width - 24, area.Bottom - Height - 24);

            label.Click += (_, _) => Close();
            _timer.Tick += (_, _) => Close();
            _timer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
