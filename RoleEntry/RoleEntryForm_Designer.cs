using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PawHaven.UI.RoleEntry
{
    public partial class RoleEntryForm
    {
        private Panel _topBar = null!;
        private PictureBox _headerLogo = null!;
        private Label _headerTitle = null!;
        private RoundedPanel _mainCard = null!;
        private PictureBox _cardLogo = null!;
        private Panel _brandTitleFlow = null!;
        private Label _lblTagline = null!;
        private RoundedPanel _badgePanel = null!;
        private Label _lblBadge = null!;
        private Label _lblWelcome = null!;
        private Label _lblSubtitle = null!;
        private FlowLayoutPanel _portalFlow = null!;
        private PictureBox _petsOverlay = null!;

        private void BuildDesign(RoleEntryConfig config)
        {
            var theme = config.Theme;

            SuspendLayout();

            Text = config.AppTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1024, 720);
            MinimumSize = new Size(920, 640);
            BackColor = theme.CreamBackground;
            DoubleBuffered = true;

            // Top olive header bar
            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = theme.OlivePrimary,
                Padding = new Padding(20, 0, 20, 0)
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

            // Centered white card with soft amber border
            _mainCard = new RoundedPanel
            {
                Size = new Size(570, 510),
                CornerRadius = 16,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1.5f,
                FillColor = theme.CardSurface,
                BackColor = Color.Transparent
            };

            // Card logo + title
            _cardLogo = new PictureBox
            {
                Size = new Size(76, 76),
                Location = new Point(110, 28),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_cardLogo, config.LogoImagePath);
            ApplyCircularClip(_cardLogo);

            _brandTitleFlow = new Panel
            {
                Size = new Size(220, 38),
                BackColor = Color.Transparent
            };
            using (var tmpFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            {
                int pawWidth = TextRenderer.MeasureText(
                    config.BrandPartOne, tmpFont, Size.Empty, TextFormatFlags.NoPadding
                ).Width;
                int havenWidth = TextRenderer.MeasureText(
                    config.BrandPartTwo, tmpFont, Size.Empty, TextFormatFlags.NoPadding
                ).Width;

                _brandTitleFlow.Size = new Size(pawWidth + havenWidth + 10, 38);
                _brandTitleFlow.Location = new Point(_cardLogo.Right + 16, _cardLogo.Top + 6);
            }
            _brandTitleFlow.Paint += (s, e) =>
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
                    new Point(pawWidth, 2), theme.AmberAccent,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );
            };

            _lblTagline = new Label
            {
                Text = config.Tagline,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(_cardLogo.Right + 18, 72),
                AutoSize = true,
                UseMnemonic = false
            };

            // Pill badge
            _badgePanel = new RoundedPanel
            {
                Size = new Size(370, 30),
                Location = new Point(100, 120),
                CornerRadius = 15,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1f,
                FillColor = theme.CreamCardFill,
                BackColor = Color.Transparent
            };

            _lblBadge = new Label
            {
                Text = config.BadgeText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            _badgePanel.Controls.Add(_lblBadge);

            // Welcome headline + subtitle
            _lblWelcome = new Label
            {
                Text = config.WelcomeTitle,
                ForeColor = theme.TextPrimary,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Location = new Point(30, 165),
                Size = new Size(510, 38),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(40, 208),
                Size = new Size(490, 52),
                TextAlign = ContentAlignment.TopCenter,
                UseMnemonic = false
            };

            // Portal role cards
            _portalFlow = new FlowLayoutPanel
            {
                Location = new Point(35, 272),
                Size = new Size(500, 212),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            foreach (var portal in config.Portals)
            {
                _portalFlow.Controls.Add(CreatePortalCard(portal, theme));
            }

            _mainCard.Controls.Add(_cardLogo);
            _mainCard.Controls.Add(_brandTitleFlow);
            _mainCard.Controls.Add(_lblTagline);
            _mainCard.Controls.Add(_badgePanel);
            _mainCard.Controls.Add(_lblWelcome);
            _mainCard.Controls.Add(_lblSubtitle);
            _mainCard.Controls.Add(_portalFlow);

            // Left overlapping pets cutout
            _petsOverlay = new PictureBox
            {
                Size = new Size(340, 480),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_petsOverlay, config.PetsBannerImagePath);

            Controls.Add(_petsOverlay);
            Controls.Add(_mainCard);
            Controls.Add(_topBar);

            Paint += (s, e) => DrawDottedBackground(e.Graphics, ClientRectangle, theme);
            Resize += (s, e) => RepositionElements();
            RepositionElements();

            ResumeLayout(false);
        }

        private Control CreatePortalCard(PortalRoleItem portal, RoleEntryTheme theme)
        {
            Color bg = portal.IsDarkStyle ? theme.OlivePrimary : theme.CreamCardFill;
            Color border = portal.IsDarkStyle ? theme.OlivePrimary : theme.AmberBorder;
            Color titleColor = portal.IsDarkStyle ? Color.White : theme.TextPrimary;
            Color descColor = portal.IsDarkStyle ? Color.FromArgb(235, 240, 225) : theme.TextMuted;

            var card = new RoundedPanel
            {
                Size = new Size(236, 204),
                CornerRadius = 12,
                FillColor = bg,
                BorderColor = border,
                BorderThickness = 1.2f,
                Margin = new Padding(6, 0, 12, 0),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            var iconBox = new RoundedPanel
            {
                Size = new Size(40, 40),
                Location = new Point(98, 16),
                CornerRadius = 8,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                BackColor = theme.AmberAccent
            };

            var iconPic = new PictureBox
            {
                Size = new Size(24, 24),
                Location = new Point(8, 8),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = theme.AmberAccent
            };
            LoadImageIfExists(iconPic, portal.IconImagePath);

            if (iconPic.Image != null)
            {
                iconBox.Controls.Add(iconPic);
                iconPic.BringToFront();
            }
            else
            {
                // Always draws crisp vector hand-heart or shield on top of the amber box
                iconBox.Paint += (s, e) => DrawRoleBadgeIcon(e.Graphics, portal.IsDarkStyle);
            }

            var lblTitle = new Label
            {
                Text = portal.Title,
                ForeColor = titleColor,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(16, 68),
                Size = new Size(204, 24),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            var lblDesc = new Label
            {
                Text = portal.Description,
                ForeColor = descColor,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                Location = new Point(16, 96),
                Size = new Size(204, 62),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            var lblAction = new Label
            {
                Text = portal.ActionText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(14, 170),
                Size = new Size(212, 22),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            EventHandler clickHandler = (s, e) => OnRoleClicked(portal.RoleKey);
            card.Click += clickHandler;
            iconBox.Click += clickHandler;
            iconPic.Click += clickHandler;
            lblTitle.Click += clickHandler;
            lblDesc.Click += clickHandler;
            lblAction.Click += clickHandler;

            card.Controls.Add(iconBox);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblAction);

            return card;
        }

        private static void DrawRoleBadgeIcon(Graphics g, bool isShield)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(45, 50, 35), 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            if (!isShield)
            {
                // Hand holding a heart (Adopter Portal)
                var heart = new[]
                {
                    new PointF(21, 20),
                    new PointF(14.5f, 14.5f),
                    new PointF(16.5f, 9.5f),
                    new PointF(21, 12.5f),
                    new PointF(25.5f, 9.5f),
                    new PointF(27.5f, 14.5f)
                };
                g.DrawClosedCurve(pen, heart, 0.25f, FillMode.Winding);

                // Cupped hand underneath
                var palm = new[]
                {
                    new PointF(9, 25),
                    new PointF(13, 21),
                    new PointF(21, 23),
                    new PointF(27, 21),
                    new PointF(30, 23),
                    new PointF(24, 29),
                    new PointF(13, 29)
                };
                g.DrawLines(pen, palm);
                g.DrawLine(pen, 9, 25, 9, 31);
                g.DrawLine(pen, 9, 31, 13, 31);
                g.DrawLine(pen, 13, 29, 13, 31);
            }
            else
            {
                // Shield with checkmark (Admin/Shelter Staff)
                var shield = new[]
                {
                    new PointF(20, 9),
                    new PointF(29, 13),
                    new PointF(27.5f, 24),
                    new PointF(20, 31),
                    new PointF(12.5f, 24),
                    new PointF(11, 13)
                };
                g.DrawPolygon(pen, shield);
                g.DrawLines(pen, new[]
                {
                    new PointF(16, 20),
                    new PointF(19, 23.5f),
                    new PointF(25, 16.5f)
                });
            }
        }

        private void RepositionElements()
        {
            int contentTop = _topBar.Height;
            int contentHeight = ClientSize.Height - contentTop;

            _mainCard.Location = new Point(
                (ClientSize.Width - _mainCard.Width) / 2,
                contentTop + (contentHeight - _mainCard.Height) / 2
            );

            _petsOverlay.Visible = _petsOverlay.Image != null;
            if (_petsOverlay.Visible)
            {
                int petHeight = (int)(ClientSize.Height * 0.68);
                int petWidth = (int)(petHeight * 0.62);
                _petsOverlay.Size = new Size(petWidth, petHeight);
                _petsOverlay.Location = new Point(-10, ClientSize.Height - petHeight);
                _petsOverlay.BringToFront();
            }

            _topBar.BringToFront();
        }

        private static void DrawDottedBackground(Graphics g, Rectangle bounds, RoleEntryTheme theme)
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

            // Larger paw print watermarks matching the prototype
            using var pawBrushDark = new SolidBrush(Color.FromArgb(48, theme.OlivePrimary));
            using var pawBrushLight = new SolidBrush(Color.FromArgb(24, theme.OlivePrimary));

            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.19f, bounds.Height * 0.25f, 2.0f, -25f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.80f, bounds.Height * 0.22f, 2.4f, 35f);
            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.82f, bounds.Height * 0.84f, 2.1f, -20f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.68f, bounds.Height * 0.90f, 1.8f, 15f);
        }

        private static void DrawPawPrint(Graphics g, Brush brush, float cx, float cy, float scale, float angle)
        {
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            g.ScaleTransform(scale, scale);

            // Larger main pad + 4 toe beans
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

                // Invoke subscribed Paint handlers AFTER drawing the background fill
                base.OnPaint(e);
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
