using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PawHaven.UI.Auth
{
    public partial class AdopterLoginForm
    {
        private Panel _topBar = null!;
        private PictureBox _headerLogo = null!;
        private Label _headerTitle = null!;
        private RoundedPanel _mainCard = null!;
        private RoundedPanel _leftPanel = null!;
        private RoundedPanel _btnBack = null!;
        private Label _lblBack = null!;
        private RoundedPanel _shelterBadge = null!;
        private Label _lblShelter = null!;
        private Label _lblWelcome = null!;
        private Label _lblSubtitle = null!;

        private Panel _rightPanel = null!;
        private PictureBox _cardLogo = null!;
        private RoundedPanel _loginPill = null!;
        private Label _lblRoleHeading = null!;
        private RoundedPanel _roleChip = null!;
        private Label _lblEmail = null!;
        private RoundedPanel _emailBox = null!;
        private TextBox _txtEmail = null!;
        private Label _lblPassword = null!;
        private RoundedPanel _passwordBox = null!;
        private TextBox _txtPassword = null!;
        private Label _btnToggleEye = null!;
        private RoundedPanel _btnLogin = null!;
        private Label _lblLogin = null!;

        private void BuildDesign(AdopterLoginConfig config)
        {
            var theme = config.Theme;
            SuspendLayout();

            Text = config.WindowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1024, 680);
            MinimumSize = new Size(920, 620);
            BackColor = theme.CreamBackground;
            DoubleBuffered = true;

            // Top olive header bar
            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = theme.OlivePrimary
            };

            _headerLogo = new PictureBox
            {
                Size = new Size(34, 34),
                Location = new Point(18, 9),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_headerLogo, config.LogoImagePath);

            _headerTitle = new Label
            {
                Text = config.AppTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 14)
            };

            _topBar.Controls.Add(_headerLogo);
            _topBar.Controls.Add(_headerTitle);

            // Centered rounded split card
            _mainCard = new RoundedPanel
            {
                Size = new Size(820, 480),
                CornerRadius = 16,
                FillColor = theme.CardSurface,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1.5f,
                BackColor = Color.Transparent
            };

            // Left olive panel (no dog/cat image)
            _leftPanel = new RoundedPanel
            {
                Location = new Point(2, 2),
                Size = new Size(310, 476),
                CornerRadius = 14,
                FillColor = theme.OlivePrimary,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _btnBack = new RoundedPanel
            {
                Location = new Point(62, 26),
                Size = new Size(186, 30),
                CornerRadius = 8,
                FillColor = theme.CreamBackground,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            _lblBack = new Label
            {
                Text = config.BackButtonText,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                 Dock = DockStyle.None,
                 Location = new Point(4, 4),
                 Size = new Size(74, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _btnBack.Controls.Add(_lblBack);
            _btnBack.Click += (s, e) => OnBackClicked();
            _lblBack.Click += (s, e) => OnBackClicked();

            _shelterBadge = new RoundedPanel
            {
                Location = new Point(45, 70),
                Size = new Size(220, 26),
                CornerRadius = 8,
                FillColor = theme.OliveDarkBadge,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _lblShelter = new Label
            {
                Text = config.ShelterBadgeText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Dock = DockStyle.None,
Location = new Point(4, 4),
Size = new Size(74, 28),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _shelterBadge.Controls.Add(_lblShelter);

            _lblWelcome = new Label
            {
                Text = config.WelcomeTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                Location = new Point(22, 130),
                Size = new Size(270, 82)
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = Color.FromArgb(238, 242, 230),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Location = new Point(22, 224),
                Size = new Size(260, 64)
            };

            _leftPanel.Controls.Add(_btnBack);
            _leftPanel.Controls.Add(_shelterBadge);
            _leftPanel.Controls.Add(_lblWelcome);
            _leftPanel.Controls.Add(_lblSubtitle);

            // Right white form panel
            _rightPanel = new Panel
            {
                Location = new Point(314, 2),
                Size = new Size(504, 476),
                BackColor = Color.White
            };

            _cardLogo = new PictureBox
            {
                Location = new Point(36, 36),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_cardLogo, config.LogoImagePath);

    var brandPanel = new Panel
{
    Size = new Size(220, 38),
    BackColor = Color.Transparent
};
brandPanel.Location = new Point(
    _cardLogo.Right + 10,
    _cardLogo.Top + (_cardLogo.Height - brandPanel.Height) / 2
);

brandPanel.Paint += (s, e) =>
{
    var g = e.Graphics;
    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    using var brandFont = new Font("Segoe UI", 18F, FontStyle.Bold);

    // Draw "Paw"
    TextRenderer.DrawText(
        g, config.BrandPartOne, brandFont,
        new Point(0, 2), theme.OlivePrimary,
        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
    );

    // Measure exact width of "Paw" and draw "Haven" right beside it
    int pawWidth = TextRenderer.MeasureText(
        g, config.BrandPartOne, brandFont,
        Size.Empty, TextFormatFlags.NoPadding
    ).Width;

    TextRenderer.DrawText(
        g, config.BrandPartTwo, brandFont,
        new Point(pawWidth, 2), theme.AmberAccent,
        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
    );
};

            _loginPill = new RoundedPanel
            {
                Location = new Point(406, 44),
                Size = new Size(64, 34),
                CornerRadius = 10,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                BackColor = Color.FromArgb(245, 245, 245),
            };
            _loginPill.Controls.Add(new Label
            {
                Text = "Login",
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
               Dock = DockStyle.None,
Location = new Point(4, 4),
Size = new Size(74, 28),
BackColor = theme.AmberAccent,

TextAlign = ContentAlignment.MiddleCenter,
            });

            _lblRoleHeading = new Label
            {
                Text = config.RoleLabel,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(38, 118),
                AutoSize = true
            };

            _roleChip = new RoundedPanel
            {
                Location = new Point(38, 142),
                Size = new Size(190, 34),
                CornerRadius = 12,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _roleChip.Controls.Add(new Label
            {
                Text = config.RoleChipText,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
              Dock = DockStyle.None,
Location = new Point(4, 4),
Size = new Size(74, 28),
BackColor = theme.AmberAccent,
TextAlign = ContentAlignment.MiddleCenter,
            });

            // Email input
            _lblEmail = new Label
            {
                Text = config.EmailLabel,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(38, 198),
                AutoSize = true
            };

            _emailBox = new RoundedPanel
            {
                Location = new Point(38, 224),
                Size = new Size(432, 42),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };

            _txtEmail = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(14, 11),
                Width = 404
            };
            _emailBox.Controls.Add(_txtEmail);

            // Password input
            _lblPassword = new Label
            {
                Text = config.PasswordLabel,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(38, 282),
                AutoSize = true
            };

            _passwordBox = new RoundedPanel
            {
                Location = new Point(38, 308),
                Size = new Size(432, 42),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };

            _txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 10.5F),
                UseSystemPasswordChar = true,
                Location = new Point(14, 11),
                Width = 370
            };

            _btnToggleEye = new Label
            {
                Text = "👁",
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(392, 9),
                Size = new Size(28, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _btnToggleEye.Click += (s, e) =>
            {
                _txtPassword.UseSystemPasswordChar = !_txtPassword.UseSystemPasswordChar;
            };

            _passwordBox.Controls.Add(_txtPassword);
            _passwordBox.Controls.Add(_btnToggleEye);

            // Login button
            _btnLogin = new RoundedPanel
            {
                Location = new Point(38, 382),
                Size = new Size(432, 46),
                CornerRadius = 10,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            _lblLogin = new Label
            {
                Text = config.LoginButtonText,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
               Dock = DockStyle.None,
Location = new Point(4, 4),
Size = new Size(74, 28),
BackColor = theme.AmberAccent,
TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _btnLogin.Controls.Add(_lblLogin);
            _btnLogin.Click += (s, e) => OnLoginClicked(_txtEmail.Text.Trim(), _txtPassword.Text);
            _lblLogin.Click += (s, e) => OnLoginClicked(_txtEmail.Text.Trim(), _txtPassword.Text);

            _rightPanel.Controls.Add(_cardLogo);
            _rightPanel.Controls.Add(brandPanel);
            _rightPanel.Controls.Add(_loginPill);
            // Widen _loginPill so both "Login" and "Sign Up" fit comfortably
_loginPill.Size = new Size(156, 36);
_loginPill.Location = new Point(
    _rightPanel.ClientSize.Width - _loginPill.Width - 36,
    _cardLogo.Top + (_cardLogo.Height - _loginPill.Height) / 2
);

// Add the Sign Up button on the right half of _loginPill
var btnSignUpTab = new Button
{
    Text = "Sign Up",
    Size = new Size(74, 28),
    Location = new Point(78, 4),
    FlatStyle = FlatStyle.Flat,
    BackColor = Color.FromArgb(245, 245, 245),
    ForeColor = Color.Gray,
    Font = new Font("Segoe UI", 9F, FontStyle.Regular),
    Cursor = Cursors.Hand
};
btnSignUpTab.FlatAppearance.BorderSize = 0;

_loginPill.Controls.Add(btnSignUpTab);
btnSignUpTab.BringToFront();
            _rightPanel.Controls.Add(_lblRoleHeading);
            _rightPanel.Controls.Add(_roleChip);
            _rightPanel.Controls.Add(_lblEmail);
            _rightPanel.Controls.Add(_emailBox);
            _rightPanel.Controls.Add(_lblPassword);
            _rightPanel.Controls.Add(_passwordBox);
            _rightPanel.Controls.Add(_btnLogin);

            _mainCard.Controls.Add(_leftPanel);
            _mainCard.Controls.Add(_rightPanel);

            Controls.Add(_mainCard);
            Controls.Add(_topBar);

            Paint += (s, e) => DrawDottedBackground(e.Graphics, ClientRectangle, theme);
            Resize += (s, e) => CenterCard();
            CenterCard();

            ResumeLayout(false);
        }

        private void CenterCard()
        {
            int contentTop = _topBar.Height;
            int contentHeight = ClientSize.Height - contentTop;
            _mainCard.Location = new Point(
                (ClientSize.Width - _mainCard.Width) / 2,
                contentTop + (contentHeight - _mainCard.Height) / 2
            );
            _topBar.BringToFront();
        }

        private static void DrawDottedBackground(Graphics g, Rectangle bounds, AdopterLoginTheme theme)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var oliveBrush = new SolidBrush(Color.FromArgb(140, theme.DotOlive));
            using var amberBrush = new SolidBrush(Color.FromArgb(160, theme.DotAmber));

            int spacing = 48;
            for (int y = 72; y < bounds.Height; y += spacing)
            {
                for (int x = 16; x < bounds.Width; x += spacing)
                {
                    var brush = ((x / spacing) + (y / spacing)) % 2 == 0 ? oliveBrush : amberBrush;
                    g.FillEllipse(brush, x, y, 5, 5);
                }
            }
        }

        private static void LoadImageIfExists(PictureBox box, string path)
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                box.Image = Image.FromFile(path);
            }
        }

        private class RoundedPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public int CornerRadius { get; set; } = 12;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color FillColor { get; set; } = Color.White;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BorderColor { get; set; } = Color.LightGray;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public float BorderThickness { get; set; } = 1f;

            public RoundedPanel()
            {
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new RectangleF(1, 1, Width - 2, Height - 2);
                using var path = CreateRoundedPath(rect, CornerRadius);
                using var fill = new SolidBrush(FillColor);
                e.Graphics.FillPath(fill, path);

                if (BorderThickness > 0)
                {
                    using var pen = new Pen(BorderColor, BorderThickness);
                    e.Graphics.DrawPath(pen, path);
                }
            }

            private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
            {
                float d = radius * 2f;
                var path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}