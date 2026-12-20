using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PawHaven.UI.Admin
{
    public partial class AdminLoginForm
    {
        private AdminLoginConfig _config = null!;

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
        private PictureBox _petsOverlay = null!;

        private Panel _rightPanel = null!;
        private PictureBox _cardLogo = null!;
        private RoundedPanel _authToggleContainer = null!;
        private Label _lblRoleHeading = null!;
        private RoundedPanel _roleChip = null!;
        private Label _lblEmail = null!;
        private RoundedPanel _emailBox = null!;
        private TextBox _txtEmail = null!;
        private Label _lblPassword = null!;
        private RoundedPanel _passwordBox = null!;
        private TextBox _txtPassword = null!;
        private Panel _btnToggleEye = null!;
        private RoundedPanel _btnSubmit = null!;
        private Label _lblSubmit = null!;

        private void BuildDesign(AdminLoginConfig config)
        {
            _config = config;
            var theme = config.Theme;
            SuspendLayout();

            Text = config.WindowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1040, 720);
            MinimumSize = new Size(920, 640);
            BackColor = theme.CreamBackground;
            DoubleBuffered = true;
            ResizeRedraw = true;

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
            ApplyCircularClip(_headerLogo);

            _headerTitle = new Label
            {
                Text = config.AppTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 14),
                UseMnemonic = false
            };

            _topBar.Controls.Add(_headerLogo);
            _topBar.Controls.Add(_headerTitle);

            // Centered rounded split card
            _mainCard = new RoundedPanel
            {
                Size = new Size(820, 490),
                CornerRadius = 16,
                FillColor = theme.CardSurface,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1.5f,
                BackColor = Color.Transparent
            };

            // Left olive panel
            _leftPanel = new RoundedPanel
            {
                Location = new Point(2, 2),
                Size = new Size(310, 486),
                CornerRadius = 14,
                FillColor = theme.OlivePrimary,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _btnBack = new RoundedPanel
            {
                Location = new Point(22, 24),
                Size = new Size(156, 30),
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
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            _btnBack.Controls.Add(_lblBack);
            _btnBack.Click += (s, e) => OnBackClicked();
            _lblBack.Click += (s, e) => OnBackClicked();

            _shelterBadge = new RoundedPanel
            {
                Location = new Point(22, 66),
                Size = new Size(216, 26),
                CornerRadius = 8,
                FillColor = theme.OliveDarkBadge,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _lblShelter = new Label
            {
                Text = config.ShelterBadgeText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            _shelterBadge.Controls.Add(_lblShelter);

            _lblWelcome = new Label
            {
                Text = config.WelcomeTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19.5F, FontStyle.Bold),
                Location = new Point(22, 110),
                Size = new Size(268, 92),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = Color.FromArgb(238, 242, 230),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(22, 208),
                Size = new Size(266, 72),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _petsOverlay = new PictureBox
            {
                Location = new Point(6, 260),
                Size = new Size(195, 224),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_petsOverlay, config.PetsImagePath);
            _petsOverlay.Visible = _petsOverlay.Image != null;

            _leftPanel.Controls.Add(_btnBack);
            _leftPanel.Controls.Add(_shelterBadge);
            _leftPanel.Controls.Add(_lblWelcome);
            _leftPanel.Controls.Add(_lblSubtitle);
            _leftPanel.Controls.Add(_petsOverlay);

            // Right white form panel
            _rightPanel = new Panel
            {
                Location = new Point(314, 2),
                Size = new Size(504, 486),
                BackColor = Color.White
            };

            _cardLogo = new PictureBox
            {
                Location = new Point(38, 28),
                Size = new Size(46, 46),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_cardLogo, config.LogoImagePath);
            ApplyCircularClip(_cardLogo);

            var brandPanel = new Panel
            {
                Size = new Size(190, 38),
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

                TextRenderer.DrawText(
                    g, config.BrandPartOne, brandFont,
                    new Point(0, 2), theme.OlivePrimary,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );

                int pawWidth = TextRenderer.MeasureText(
                    g, config.BrandPartOne, brandFont,
                    Size.Empty, TextFormatFlags.NoPadding
                ).Width;

                TextRenderer.DrawText(
                    g, config.BrandPartTwo, brandFont,
                    new Point(pawWidth, 2), ColorTranslator.FromHtml("#B45309"),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );
            };

            // Single "Login" pill (Admin Portal only)
            _authToggleContainer = new RoundedPanel
            {
                Size = new Size(80, 40),
                CornerRadius = 12,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _authToggleContainer.Location = new Point(
                _rightPanel.Width - _authToggleContainer.Width - 36,
                _cardLogo.Top + (_cardLogo.Height - _authToggleContainer.Height) / 2
            );

            _authToggleContainer.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                var onlyLogin = new RectangleF(4, 4, 72, 32);
                using var pillPath = RoundedPanel.CreateRoundedPath(onlyLogin, 9);
                using var pillBrush = new SolidBrush(theme.AmberAccent);
                g.FillPath(pillBrush, pillPath);

                using var font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
                TextRenderer.DrawText(
                    g, config.LoginPillText, font,
                    Rectangle.Round(onlyLogin),
                    theme.TextDark,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );
            };

            // Stacked ACCOUNT ROLE + rounded Admin/Shelter Staff chip with shield icon
            _lblRoleHeading = new Label
            {
                Text = config.RoleLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 96),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _roleChip = new RoundedPanel
            {
                Location = new Point(38, 120),
                Size = new Size(236, 32),
                CornerRadius = 11,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _roleChip.Paint += (s, e) =>
            {
                DrawSmallShield(e.Graphics, 42, 16, theme.OlivePrimary);
                TextRenderer.DrawText(
                    e.Graphics,
                    config.RoleChipText,
                    new Font("Segoe UI", 9.2F, FontStyle.Bold),
                    new Rectangle(58, 0, 170, _roleChip.Height),
                    theme.OlivePrimary,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                );
            };

            // Email input
            _lblEmail = new Label
            {
                Text = config.EmailLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 178),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _emailBox = new RoundedPanel
            {
                Location = new Point(38, 200),
                Size = new Size(428, 42),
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
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(14, 12),
                Width = 400,
                Text = config.DefaultEmail
            };
            _emailBox.Controls.Add(_txtEmail);

            // Password input
            _lblPassword = new Label
            {
                Text = config.PasswordLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 262),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _passwordBox = new RoundedPanel
            {
                Location = new Point(38, 284),
                Size = new Size(428, 42),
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
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                Location = new Point(14, 12),
                Width = 368,
                Text = config.DefaultPassword
            };

            _btnToggleEye = new Panel
            {
                Size = new Size(28, 24),
                Location = new Point(390, 9),
                BackColor = theme.InputFill,
                Cursor = Cursors.Hand
            };
            _btnToggleEye.Paint += (s, e) => DrawEyeIcon(e.Graphics, _txtPassword.UseSystemPasswordChar, theme.TextMuted);
            _btnToggleEye.Click += (s, e) =>
            {
                _txtPassword.UseSystemPasswordChar = !_txtPassword.UseSystemPasswordChar;
                _btnToggleEye.Invalidate();
            };

            _passwordBox.Controls.Add(_txtPassword);
            _passwordBox.Controls.Add(_btnToggleEye);

            // Submit Button
            _btnSubmit = new RoundedPanel
            {
                Location = new Point(38, 360),
                Size = new Size(428, 46),
                CornerRadius = 10,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            _lblSubmit = new Label
            {
                Text = config.LoginButtonText,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            _btnSubmit.Controls.Add(_lblSubmit);
            _btnSubmit.Click += (s, e) => OnLoginClicked(_txtEmail.Text.Trim(), _txtPassword.Text);
            _lblSubmit.Click += (s, e) => OnLoginClicked(_txtEmail.Text.Trim(), _txtPassword.Text);

            _rightPanel.Controls.AddRange(new Control[]
            {
                _cardLogo, brandPanel, _authToggleContainer,
                _lblRoleHeading, _roleChip,
                _lblEmail, _emailBox,
                _lblPassword, _passwordBox,
                _btnSubmit
            });

            _mainCard.Controls.Add(_leftPanel);
            _mainCard.Controls.Add(_rightPanel);

            Controls.Add(_mainCard);
            Controls.Add(_topBar);

            Paint += (s, e) => DrawDottedBackground(e.Graphics, ClientRectangle, theme);
            Resize += (s, e) => CenterCard();

            Shown += (s, e) =>
{
    _txtEmail.SelectionLength = 0;
    _txtEmail.SelectionStart = _txtEmail.Text.Length;
};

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

        private static void DrawSmallShield(Graphics g, float cx, float cy, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.7f) { LineJoin = LineJoin.Round };
            var pts = new[]
            {
                new PointF(cx, cy - 7),
                new PointF(cx + 6, cy - 4),
                new PointF(cx + 5, cy + 2),
                new PointF(cx, cy + 7),
                new PointF(cx - 5, cy + 2),
                new PointF(cx - 6, cy - 4)
            };
            g.DrawPolygon(pen, pts);
        }

        private static void DrawEyeIcon(Graphics g, bool hidden, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.6f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            g.DrawArc(pen, 4, 6, 20, 14, 190, 160);
            g.DrawArc(pen, 4, 4, 20, 14, 10, 160);
            g.DrawEllipse(pen, 11, 9, 6, 6);
            if (!hidden)
            {
                g.DrawLine(pen, 6, 19, 22, 5);
            }
        }

        private static void DrawDottedBackground(Graphics g, Rectangle bounds, AdminLoginTheme theme)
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

            using var pawBrushDark = new SolidBrush(Color.FromArgb(48, theme.OlivePrimary));
            using var pawBrushLight = new SolidBrush(Color.FromArgb(24, theme.OlivePrimary));

            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.19f, bounds.Height * 0.25f, 2.0f, -25f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.80f, bounds.Height * 0.22f, 2.4f, 35f);
            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.82f, bounds.Height * 0.84f, 2.1f, -20f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.10f, bounds.Height * 0.88f, 2.2f, 20f);
        }

        private static void DrawPawPrint(Graphics g, Brush brush, float cx, float cy, float scale, float angle)
        {
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            g.ScaleTransform(scale, scale);

            g.FillEllipse(brush, -26, -10, 52, 42);
            g.FillEllipse(brush, -32, -36, 17, 24);
            g.FillEllipse(brush, -13, -46, 17, 26);
            g.FillEllipse(brush, 8, -46, 17, 26);
            g.FillEllipse(brush, 25, -34, 17, 24);

            g.Restore(state);
        }

        private static void ApplyCircularClip(PictureBox pb)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);
        }

        private static void LoadImageIfExists(PictureBox box, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            string fullPath = Path.IsPathRooted(path)
                ? path
                : Path.Combine(AppContext.BaseDirectory, path);

            if (File.Exists(fullPath))
            {
                using var temp = Image.FromFile(fullPath);
                box.Image = new Bitmap(temp);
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

                base.OnPaint(e);
            }

            public static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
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