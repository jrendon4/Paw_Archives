using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI.Auth
{
    public partial class AdopterLoginForm
    {
        private readonly SqlAuthRepository _authRepo = new();
        private AdopterLoginConfig _config = null!;
        private bool _isSignUpMode;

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

        // Shared Login / Sign Up fields
        private Label _lblEmail = null!;
        private RoundedPanel _emailBox = null!;
        private TextBox _txtEmail = null!;
        private Label _lblPassword = null!;
        private RoundedPanel _passwordBox = null!;
        private TextBox _txtPassword = null!;
        private Panel _btnToggleEye = null!;
        private RoundedPanel _btnSubmit = null!;
        private Label _lblSubmit = null!;

        // Sign Up only fields
        private Label _lblFirstName = null!;
        private RoundedPanel _firstNameBox = null!;
        private TextBox _txtFirstName = null!;
        private Label _lblLastName = null!;
        private RoundedPanel _lastNameBox = null!;
        private TextBox _txtLastName = null!;
        private Label _lblContact = null!;
        private RoundedPanel _contactBox = null!;
        private TextBox _txtContact = null!;
        private Label _lblGender = null!;
        private RoundedPanel _genderBox = null!;
        private ComboBox _cmbGender = null!;
        private Label _lblAddress = null!;
        private RoundedPanel _addressBox = null!;
        private TextBox _txtAddress = null!;

        private void BuildDesign(AdopterLoginConfig config)
        {
            _config = config;
            var theme = config.Theme;
            SuspendLayout();

            Text = config.WindowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1040, 740);
            MinimumSize = new Size(920, 660);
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
                Size = new Size(820, 560),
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
                Size = new Size(310, 556),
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
                Size = new Size(266, 95),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _petsOverlay = new PictureBox
            {
                Location = new Point(6, 315),
                Size = new Size(195, 235),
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
                Size = new Size(504, 556),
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

            // Rounded "Login | Sign Up" pill toggle (custom painted so the orange pill never disappears)
            _authToggleContainer = new RoundedPanel
            {
                Size = new Size(156, 40),
                CornerRadius = 12,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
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

                var loginRect = new RectangleF(4, 4, 70, 32);
                var signUpRect = new RectangleF(76, 4, 76, 32);
                var activeRect = _isSignUpMode ? signUpRect : loginRect;

                using var pillPath = RoundedPanel.CreateRoundedPath(activeRect, 9);
                using var pillBrush = new SolidBrush(theme.AmberAccent);
                g.FillPath(pillBrush, pillPath);

                using var font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
                TextRenderer.DrawText(
                    g, config.LoginPillText, font,
                    Rectangle.Round(loginRect),
                    _isSignUpMode ? theme.OlivePrimary : theme.TextDark,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );

                TextRenderer.DrawText(
                    g, config.SignUpPillText, font,
                    Rectangle.Round(signUpRect),
                    _isSignUpMode ? theme.TextDark : theme.OlivePrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );
            };

            _authToggleContainer.MouseClick += (s, e) =>
            {
                bool clickedSignUp = e.X >= 75;
                if (clickedSignUp != _isSignUpMode)
                    SetAuthMode(clickedSignUp);
            };

            // Stacked ACCOUNT ROLE + rounded chip with heart outline
            _lblRoleHeading = new Label
            {
                Text = config.RoleLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 92),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _roleChip = new RoundedPanel
            {
                Location = new Point(38, 114),
                Size = new Size(192, 30),
                CornerRadius = 11,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _roleChip.Paint += (s, e) =>
            {
                DrawSmallHeart(e.Graphics, 44, 15, ColorTranslator.FromHtml("#B45309"));
                TextRenderer.DrawText(
                    e.Graphics,
                    config.RoleChipText.Replace("♡", "").Trim(),
                    new Font("Segoe UI", 9.2F, FontStyle.Bold),
                    new Rectangle(60, 0, 120, _roleChip.Height),
                    theme.OlivePrimary,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                );
            };

            // Sign Up Row 1: First Name | Last Name
            _lblFirstName = CreateFieldLabel(config.FirstNameLabel, 38, 158, theme);
            (_firstNameBox, _txtFirstName) = CreateTextInput(38, 178, 206, 36, config.FirstNamePlaceholder, theme);

            _lblLastName = CreateFieldLabel(config.LastNameLabel, 260, 158, theme);
            (_lastNameBox, _txtLastName) = CreateTextInput(260, 178, 206, 36, config.LastNamePlaceholder, theme);

            // Sign Up Row 2: Contact Number | Gender
            _lblContact = CreateFieldLabel(config.ContactLabel, 38, 224, theme);
            (_contactBox, _txtContact) = CreateTextInput(38, 244, 206, 36, config.ContactPlaceholder, theme);

            _lblGender = CreateFieldLabel(config.GenderLabel, 260, 224, theme);
            _genderBox = new RoundedPanel
            {
                Location = new Point(260, 244),
                Size = new Size(206, 36),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _cmbGender = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(12, 7),
                Width = 182
            };
            _cmbGender.Items.AddRange(new object[] { "Female", "Male", "Prefer not to say" });
            _cmbGender.SelectedIndex = 0;
            _genderBox.Controls.Add(_cmbGender);

            // Sign Up Row 3: City/Address
            _lblAddress = CreateFieldLabel(config.AddressLabel, 38, 290, theme);
            (_addressBox, _txtAddress) = CreateTextInput(38, 310, 428, 36, config.AddressPlaceholder, theme);

            // Shared: Email & Password (positioned by SetAuthMode)
            _lblEmail = CreateFieldLabel(config.EmailLabel, 38, 192, theme);
            (_emailBox, _txtEmail) = CreateTextInput(38, 218, 428, 38, "", theme);

            _lblPassword = CreateFieldLabel(config.PasswordLabel, 38, 282, theme);
            _passwordBox = new RoundedPanel
            {
                Location = new Point(38, 308),
                Size = new Size(428, 38),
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
                Location = new Point(14, 10),
                Width = 368
            };
            _btnToggleEye = new Panel
            {
                Size = new Size(28, 24),
                Location = new Point(390, 7),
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
                Location = new Point(38, 488),
                Size = new Size(428, 44),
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
            _btnSubmit.Click += (s, e) => HandleSubmit();
            _lblSubmit.Click += (s, e) => HandleSubmit();

            _rightPanel.Controls.AddRange(new Control[]
            {
                _cardLogo, brandPanel, _authToggleContainer,
                _lblRoleHeading, _roleChip,
                _lblFirstName, _firstNameBox, _lblLastName, _lastNameBox,
                _lblContact, _contactBox, _lblGender, _genderBox,
                _lblAddress, _addressBox,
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

            SetAuthMode(false);
            CenterCard();
            ResumeLayout(false);
        }

        private void SetAuthMode(bool signUp)
        {
            _isSignUpMode = signUp;

            if (signUp)
            {
                _lblWelcome.Text = _config.SignUpWelcomeTitle;
                _lblSubtitle.Text = _config.SignUpWelcomeSubtitle;
                _lblSubmit.Text = _config.SignUpButtonText;

                _mainCard.Height = 560;
                _leftPanel.Height = 556;
                _rightPanel.Height = 556;
                _petsOverlay.Top = 315;

                _lblEmail.Location = new Point(38, 356);
                _emailBox.Location = new Point(38, 376);
                _lblPassword.Location = new Point(38, 422);
                _passwordBox.Location = new Point(38, 442);
                _btnSubmit.Location = new Point(38, 494);
            }
            else
            {
                _lblWelcome.Text = _config.WelcomeTitle;
                _lblSubtitle.Text = _config.WelcomeSubtitle;
                _lblSubmit.Text = _config.LoginButtonText;

                _mainCard.Height = 490;
                _leftPanel.Height = 486;
                _rightPanel.Height = 486;
                _petsOverlay.Top = 285;

                _lblEmail.Location = new Point(38, 178);
                _emailBox.Location = new Point(38, 200);
                _lblPassword.Location = new Point(38, 260);
                _passwordBox.Location = new Point(38, 282);
                _btnSubmit.Location = new Point(38, 360);
            }

            _lblFirstName.Visible = _firstNameBox.Visible = signUp;
            _lblLastName.Visible = _lastNameBox.Visible = signUp;
            _lblContact.Visible = _contactBox.Visible = signUp;
            _lblGender.Visible = _genderBox.Visible = signUp;
            _lblAddress.Visible = _addressBox.Visible = signUp;

            _authToggleContainer.Invalidate();
            CenterCard();
        }

        private void HandleSubmit()
        {
            if (_isSignUpMode)
            {
                var missing = new List<string>();
                if (string.IsNullOrWhiteSpace(_txtFirstName.Text)) missing.Add("First Name");
                if (string.IsNullOrWhiteSpace(_txtLastName.Text)) missing.Add("Last Name");
                if (string.IsNullOrWhiteSpace(_txtContact.Text)) missing.Add("Contact Number");
                if (string.IsNullOrWhiteSpace(_txtAddress.Text)) missing.Add("City/Address");
                if (string.IsNullOrWhiteSpace(_txtEmail.Text)) missing.Add("Email Address");
                if (_txtPassword.Text.Length < 6) missing.Add("Password (min 6 chars)");

                if (missing.Count > 0)
                {
                    MessageBox.Show(
                        "Please complete: " + string.Join(", ", missing),
                        "PawHaven",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                var newUser = new User
                {
                    FirstName = _txtFirstName.Text.Trim(),
                    LastName = _txtLastName.Text.Trim(),
                    Gender = _cmbGender.SelectedItem?.ToString() ?? "Prefer not to say",
                    ContactNumber = _txtContact.Text.Trim(),
                    Address = _txtAddress.Text.Trim(),
                    Email = _txtEmail.Text.Trim(),
                    Password = _txtPassword.Text
                };

                if (_authRepo.RegisterAdopter(newUser, out string err))
                {
                    MessageBox.Show(
                        "Adopter account created in MySQL! You can now log in.",
                        "Welcome to PawHaven",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    SetAuthMode(false);
                }
                else
                {
                    MessageBox.Show(err, "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                UserSession.SelectedRole = "Adopter";
                var user = _authRepo.Login(_txtEmail.Text.Trim(), _txtPassword.Text, UserSession.SelectedRole, out string err);
                if (user == null)
                {
                    MessageBox.Show(err, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UserSession.CurrentUser = user;
                OpenAdopterBrowse();
            }
        }

        private static Label CreateFieldLabel(string text, int x, int y, AdopterLoginTheme theme)
        {
            return new Label
            {
                Text = text,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
        }

        private static (RoundedPanel box, TextBox txt) CreateTextInput(
            int x, int y, int width, int height, string placeholder, AdopterLoginTheme theme)
        {
            var box = new RoundedPanel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };

            var txt = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
                Location = new Point(14, (height - 18) / 2),
                Width = width - 28,
                PlaceholderText = placeholder
            };
            box.Controls.Add(txt);
            return (box, txt);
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

        private static void DrawSmallHeart(Graphics g, float cx, float cy, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.8f) { LineJoin = LineJoin.Round };
            var pts = new[]
            {
                new PointF(cx, cy + 6),
                new PointF(cx - 7, cy - 1),
                new PointF(cx - 4, cy - 6),
                new PointF(cx, cy - 3),
                new PointF(cx + 4, cy - 6),
                new PointF(cx + 7, cy - 1)
            };
            g.DrawClosedCurve(pen, pts, 0.25f, FillMode.Winding);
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