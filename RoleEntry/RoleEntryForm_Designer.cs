using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;

namespace PawHaven.UI.RoleEntry
{
    public partial class RoleEntryForm
    {
        private Panel _topBar;
        private PictureBox _headerLogo;
        private Label _headerTitle;
        private RoundedPanel _mainCard;
        private PictureBox _cardLogo;
        private Panel _brandTitleFlow = null!;
        private Label _lblBrandOne;
        private Label _lblBrandTwo;
        private Label _lblTagline;
        private RoundedPanel _badgePanel;
        private Label _lblBadge;
        private Label _lblWelcome;
        private Label _lblSubtitle;
        private FlowLayoutPanel _portalFlow;
        private PictureBox _petsOverlay;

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

            // Centered white card with soft amber border
            _mainCard = new RoundedPanel
            {
                Size = new Size(570, 500),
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

            _brandTitleFlow = new Panel
{
   Location = new Point(250, 96),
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

    int totalWidth = pawWidth + havenWidth;
_brandTitleFlow.Size = new Size(totalWidth + 10, 38);
_brandTitleFlow.Location = new Point(
    _cardLogo.Right + 16,  // Same left edge as "Where Every Paw Finds A Home"
    _cardLogo.Top + 4      // Top half beside the logo, right above the tagline
);
}
_brandTitleFlow.Paint += (s, e) =>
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

            _lblTagline = new Label
            {
                Text = config.Tagline,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(202, 74),
                AutoSize = true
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
                TextAlign = ContentAlignment.MiddleCenter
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
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(40, 208),
                Size = new Size(490, 52),
                TextAlign = ContentAlignment.TopCenter
            };

            // Portal role cards (generated dynamically from config.Portals)
            _portalFlow = new FlowLayoutPanel
            {
                Location = new Point(35, 272),
                Size = new Size(500, 200),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            foreach (var portal in config.Portals)
{
    var card = CreatePortalCard(portal, theme);
    _portalFlow.Controls.Add(card);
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

            Controls.Add(_petsOverlay);
            Controls.Add(_mainCard);
        }

        private Control CreatePortalCard(PortalRoleItem portal, RoleEntryTheme theme)
        {
            Color bg = portal.IsDarkStyle ? theme.OlivePrimary : theme.CreamCardFill;
            Color border = portal.IsDarkStyle ? theme.OlivePrimary : theme.AmberBorder;
            Color titleColor = portal.IsDarkStyle ? Color.White : theme.TextPrimary;
            Color descColor = portal.IsDarkStyle ? Color.FromArgb(235, 240, 225) : theme.TextMuted;

            var card = new RoundedPanel
            {
                Size = new Size(236, 190),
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
                BackColor = Color.Transparent
            };

            var iconPic = new PictureBox
            {
                Size = new Size(22, 22),
                Location = new Point(9, 9),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(iconPic, portal.IconImagePath);
            iconBox.Controls.Add(iconPic);

            var lblTitle = new Label
            {
                Text = portal.Title,
                ForeColor = titleColor,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(16, 68),
                Size = new Size(204, 24)
            };

            var lblDesc = new Label
            {
                Text = portal.Description,
                ForeColor = descColor,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                Location = new Point(16, 96),
                Size = new Size(204, 52)
            };

            var lblAction = new Label
            {
                Text = portal.ActionText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(14, 160),
                Size = new Size(212, 22)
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

       private void RepositionElements()
{
    int contentTop = _topBar.Height;
    int contentHeight = ClientSize.Height - contentTop;

    // Center the main card cleanly
    _mainCard.Location = new Point(
        (ClientSize.Width - _mainCard.Width) / 2,
        contentTop + (contentHeight - _mainCard.Height) / 2
    );

    // Only show pets image if it exists, and keep it tucked to the left of the card
    _petsOverlay.Visible = _petsOverlay.Image != null;
    if (_petsOverlay.Visible)
    {
        _petsOverlay.Location = new Point(
            Math.Max(0, _mainCard.Left - _petsOverlay.Width + 40),
            ClientSize.Height - _petsOverlay.Height
        );
        _petsOverlay.SendToBack(); // Ensures it NEVER blocks clicks on Adopter Portal
    }

    _mainCard.BringToFront();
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