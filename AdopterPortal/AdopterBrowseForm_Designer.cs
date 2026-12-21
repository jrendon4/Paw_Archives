using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using PawHaven.Models;

namespace PawHaven.UI.AdopterPortal
{
    public partial class AdopterBrowseForm
    {
        private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
        private static readonly Color OliveDark = ColorTranslator.FromHtml("#626847");
        private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
        private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
        private static readonly Color CardHeaderCream = ColorTranslator.FromHtml("#F9EBD0");
        private static readonly Color InputBg = ColorTranslator.FromHtml("#F3EFE6");
        private static readonly Color BorderWarm = ColorTranslator.FromHtml("#E2DDD0");
        private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
        private static readonly Color TulipGold = ColorTranslator.FromHtml("#E2B231");
        private static readonly Color GreenLeaf = ColorTranslator.FromHtml("#48700D");
        private static readonly Color GreenPillBg = ColorTranslator.FromHtml("#E3EED6");
        private static readonly Color AmberPillBg = ColorTranslator.FromHtml("#FBE7C6");
        private static readonly Color AmberText = ColorTranslator.FromHtml("#BC6402");
        private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");

        private Panel _topBar = null!;
        private Panel _contentHost = null!;
        private FlowLayoutPanel? _currentGalleryFlow;

        private void BuildDesign()
        {
            Text = $"PawHaven - Animal Shelter Management System ({UserSession.CurrentUser?.FullName})";
            Size = new Size(1280, 800);
            MinimumSize = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = CreamBg;
            DoubleBuffered = true;

            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Width = ClientSize.Width,
                BackColor = Olive
            };

            var topLogo = BrandLogo.CreatePictureBox(new Point(12, 7), new Size(42, 42));
            ApplyCircularClip(topLogo);

            var lblBrand = new Label
            {
                Text = "PawHaven",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(60, 6)
            };

            var lblSub = new Label
            {
                Text = "Animal Shelter Management System",
                Font = new Font("Segoe UI", 8f),
                ForeColor = ColorTranslator.FromHtml("#E6E8DE"),
                AutoSize = true,
                Location = new Point(61, 30)
            };

            var btnLogout = new Button
            {
                Text = "Log out",
                Size = new Size(106, 32),
                Location = new Point(_topBar.Width - 126, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnLogout, 10);
            btnLogout.Click += (_, _) => LogoutToHome();

            _topBar.Controls.AddRange(new Control[] { topLogo, lblBrand, lblSub, btnLogout });

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CreamBg,
                AutoScroll = true,
                HorizontalScroll = { Enabled = false, Visible = false },
                Padding = new Padding(22)
            };

            Controls.Add(_contentHost);
            Controls.Add(_topBar);
        }

        private Panel BuildHero(int totalPets, int myRequestCount)
        {
            var hero = new Panel
            {
                Location = new Point(36, 18),
                Size = new Size(1170, 148),
                BackColor = Olive
            };
            ApplyRoundedRegion(hero, 18);

            var emblem = BrandLogo.CreatePictureBox(new Point(28, 27), new Size(94, 94));
            ApplyCircularClip(emblem);

            var pillPortal = new Label
            {
                Text = "🐾  Adopter Portal",
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold),
                ForeColor = DarkText,
                BackColor = TulipGold,
                Location = new Point(142, 22),
                Size = new Size(134, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillPortal, 12);

            var lblTitle = new Label
            {
                Text = "Find Your New Best Friend",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(138, 49),
                AutoSize = true
            };

            var lblSub = new Label
            {
                Text = "Every rescued dog and cat at PawHaven Animal Shelter — Tagum City is\nvaccinated, cared for, and ready for a loving family.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = ColorTranslator.FromHtml("#EAECE2"),
                Location = new Point(142, 92),
                Size = new Size(560, 42)
            };

            var switchContainer = new Panel
            {
                Location = new Point(820, 50),
                Size = new Size(320, 46),
                BackColor = OliveDark
            };
            ApplyRoundedRegion(switchContainer, 16);

            var btnBrowseTab = new Button
            {
                Text = $"Browse Pets ({totalPets})",
                Location = new Point(5, 5),
                Size = new Size(140, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                BackColor = !_showingRequests ? Orange : OliveDark,
                ForeColor = !_showingRequests ? DarkText : Color.White,
                Cursor = Cursors.Hand
            };
            btnBrowseTab.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnBrowseTab, 12);
            btnBrowseTab.Click += (_, _) => ShowGalleryView();

            var btnReqTab = new Button
            {
                Text = $"Adoption Requests  {myRequestCount}",
                Location = new Point(149, 5),
                Size = new Size(166, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                BackColor = _showingRequests ? Orange : OliveDark,
                ForeColor = _showingRequests ? DarkText : Color.White,
                Cursor = Cursors.Hand
            };
            btnReqTab.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnReqTab, 12);
            btnReqTab.Click += (_, _) => ShowRequestsView();

            switchContainer.Controls.AddRange(new Control[] { btnBrowseTab, btnReqTab });
            hero.Controls.AddRange(new Control[] { emblem, pillPortal, lblTitle, lblSub, switchContainer });
            return hero;
        }

        private void RenderGallery()
        {
            _contentHost.Controls.Clear();
            var allAnimals = _manager.GetAllAnimals();
            int totalCount = allAnimals.Count;
            int dogCount = allAnimals.Count(a => a is Dog);
            int catCount = allAnimals.Count(a => a is Cat);
            int myReqCount = GetAdoptionsForCurrentUser().Count;

            var hero = BuildHero(totalCount, myReqCount);

            var cardAll = BuildFilterCard(
                "ALL RESCUES", "Dogs & Cats", $"{totalCount} pets to browse", "🐾",
                new Point(36, 182), _speciesFilter == "All",
                () => { _speciesFilter = "All"; RenderGallery(); });

            var cardDogs = BuildFilterCard(
                "DOGS SECTION", "Adopt a Dog", $"{dogCount} dogs to browse", "🐕",
                new Point(434, 182), _speciesFilter == "Dog",
                () => { _speciesFilter = "Dog"; RenderGallery(); });

            var cardCats = BuildFilterCard(
                "CATS SECTION", "Adopt a Cat", $"{catCount} cats to browse", "🐈",
                new Point(832, 182), _speciesFilter == "Cat",
                () => { _speciesFilter = "Cat"; RenderGallery(); });

            var searchBarBox = new Panel
            {
                Location = new Point(36, 286),
                Size = new Size(1170, 56),
                BackColor = CardBg
            };
            ApplyRoundedRegion(searchBarBox, 16);
            searchBarBox.Paint += (_, e) => DrawRoundedBorder(e.Graphics, searchBarBox.ClientRectangle, 16, BorderWarm, 1);

            var inputWrap = new Panel
            {
                Location = new Point(14, 9),
                Size = new Size(985, 38),
                BackColor = Color.White
            };
            ApplyRoundedRegion(inputWrap, 18);
            inputWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, inputWrap.ClientRectangle, 18, BorderWarm, 1);

            var lblSearchIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI Emoji", 10),
                ForeColor = Color.Gray,
                Location = new Point(12, 9),
                AutoSize = true
            };

            var txtSearch = new TextBox
            {
                Text = _searchText,
                PlaceholderText = "Search by name, breed, size (Small/Medium/Large), or coat color...",
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9.8f),
                Location = new Point(44, 9),
                Width = 925
            };
            inputWrap.Controls.AddRange(new Control[] { lblSearchIcon, txtSearch });

            var availWrap = new Panel
            {
                Location = new Point(1012, 9),
                Size = new Size(144, 38),
                BackColor = Color.White
            };
            ApplyRoundedRegion(availWrap, 18);
            availWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, availWrap.ClientRectangle, 18, BorderWarm, 1);

            var chkAvailable = new CheckBox
            {
                Text = "Available Only",
                Checked = _availableOnly,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(16, 9),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            availWrap.Controls.Add(chkAvailable);

            searchBarBox.Controls.AddRange(new Control[] { inputWrap, availWrap });

            var lblJump = new Label
            {
                Text = "Jump to more pets ↓",
                Font = new Font("Segoe UI", 8.8f, FontStyle.Underline | FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(1040, 348),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblJump.Click += (_, _) =>
            {
                if (_currentGalleryFlow != null && _currentGalleryFlow.Controls.Count > 3)
                {
                    _contentHost.ScrollControlIntoView(_currentGalleryFlow.Controls[3]);
                }
            };

            var galleryFlow = new FlowLayoutPanel
            {
                Location = new Point(36, 374),
                Size = new Size(1190, 520),
                BackColor = CreamBg,
                WrapContents = true,
                AutoScroll = false
            };
            _currentGalleryFlow = galleryFlow;

            void RenderPetCards()
            {
                galleryFlow.Controls.Clear();
                AnimalStatus? statusFilter = _availableOnly ? AnimalStatus.Available : null;
                var pets = _manager.SearchAnimals(txtSearch.Text, _speciesFilter, statusFilter);

                if (_availableOnly)
                {
                    var pendingAnimalIds = GetAdoptionsForCurrentUser()
                        .Where(t => t.Status != AdoptionStatus.Cancelled)
                        .Select(t => t.AnimalId)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    pets = pets.Where(p => !pendingAnimalIds.Contains(p.AnimalId)).ToList();
                }

                int rows = Math.Max(1, (int)Math.Ceiling(pets.Count / 3.0));
                galleryFlow.Height = rows * 378 + 20;

                foreach (var pet in pets)
                {
                    galleryFlow.Controls.Add(BuildPetCard(pet));
                }

                if (pets.Count == 0)
                {
                    galleryFlow.Controls.Add(new Label
                    {
                        Text = "No shelter pets match your current filter.",
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        ForeColor = Color.DimGray,
                        Padding = new Padding(12, 20, 0, 0),
                        AutoSize = true
                    });
                }
            }

            txtSearch.TextChanged += (_, _) =>
            {
                _searchText = txtSearch.Text;
                RenderPetCards();
            };
            chkAvailable.CheckedChanged += (_, _) =>
            {
                _availableOnly = chkAvailable.Checked;
                RenderPetCards();
            };

            RenderPetCards();
            _contentHost.Controls.AddRange(new Control[]
            {
                hero, cardAll, cardDogs, cardCats, searchBarBox, lblJump, galleryFlow
            });
        }

        private Panel BuildFilterCard(string eyebrow, string title, string sub, string icon, Point loc, bool active, Action onClick)
        {
            var card = new Panel
            {
                Location = loc,
                Size = new Size(374, 86),
                BackColor = active ? ColorTranslator.FromHtml("#FFFBF2") : CardBg,
                Cursor = Cursors.Hand
            };
            ApplyRoundedRegion(card, 16);
            card.Paint += (_, e) => DrawRoundedBorder(
                e.Graphics, card.ClientRectangle, 16,
                active ? Orange : BorderWarm, active ? 2 : 1);

            var lblEyebrow = new Label
            {
                Text = eyebrow,
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = AmberText,
                Location = new Point(18, 12),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(16, 30),
                AutoSize = true,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };
            var lblSub = new Label
            {
                Text = sub,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.DimGray,
                Location = new Point(18, 56),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 20),
                Location = new Point(304, 22),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            card.Click += (_, _) => onClick();
            foreach (Control c in new Control[] { lblEyebrow, lblTitle, lblSub, lblIcon })
                c.Click += (_, _) => onClick();

            card.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, lblSub, lblIcon });
            return card;
        }

        private Panel BuildPetCard(Animal pet)
        {
            var card = new Panel
            {
                Size = new Size(374, 356),
                Margin = new Padding(0, 0, 22, 22),
                BackColor = CardBg
            };
            ApplyRoundedRegion(card, 16);
            card.Paint += (_, e) => DrawRoundedBorder(e.Graphics, card.ClientRectangle, 16, BorderWarm, 1);

            var topVisual = new Panel
            {
                Location = new Point(1, 1),
                Size = new Size(372, 134),
                BackColor = CardHeaderCream
            };

            bool isAvail = pet.Status == AnimalStatus.Available;
            bool isCare = pet.Status == AnimalStatus.UnderCare;

            string statusLabel = isAvail ? "• Available" : isCare ? "• Under Care" : "• Adopted";
            Color statusBg = isAvail ? GreenPillBg : isCare ? AmberPillBg : ColorTranslator.FromHtml("#E6E4DC");
            Color statusFg = isAvail ? GreenLeaf : isCare ? AmberText : Color.DimGray;

            var pillStatus = new Label
            {
                Text = statusLabel,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                BackColor = statusBg,
                ForeColor = statusFg,
                Location = new Point(14, 12),
                Size = new Size(92, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillStatus, 12);

            var pillId = new Label
            {
                Text = $"{pet.GetAnimalType()} • {pet.AnimalId}",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = OliveDark,
                ForeColor = Color.White,
                Location = new Point(256, 12),
                Size = new Size(102, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillId, 12);

            var rawPhoto = TryLoadPetBitmap(pet.PhotoPath);
            if (rawPhoto != null)
            {
                var bannerPhoto = CropToCover(rawPhoto, topVisual.Width, topVisual.Height);
                rawPhoto.Dispose();

                var picPet = new PictureBox
                {
                    Image = bannerPhoto,
                    SizeMode = PictureBoxSizeMode.Normal,
                    Location = new Point(0, 0),
                    Size = topVisual.Size,
                    BackColor = CardHeaderCream
                };
                picPet.Disposed += (_, _) => bannerPhoto.Dispose();
                topVisual.Controls.Add(picPet);
            }
            else
            {
                topVisual.Controls.Add(new Label
                {
                    Text = pet is Dog ? "🐕" : "🐈",
                    Font = new Font("Segoe UI Emoji", 34),
                    Location = new Point(150, 42),
                    AutoSize = true
                });
            }

            topVisual.Controls.AddRange(new Control[] { pillStatus, pillId });
            pillStatus.BringToFront();
            pillId.BringToFront();

            var lblName = new Label
            {
                Text = pet.Name,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(16, 148),
                AutoSize = true
            };

            var pillAgeGender = new Label
            {
                Text = $"{FormatAnimalAge(pet, shortForm: true)} • {pet.Gender}",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                BackColor = InputBg,
                ForeColor = DarkText,
                Location = new Point(244, 150),
                Size = new Size(114, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillAgeGender, 8);

            var lblBreed = new Label
            {
                Text = pet.Breed,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(18, 179),
                AutoSize = true
            };

            string attrText = pet is Dog d ? $"Size: {d.Size}" : pet is Cat c ? $"Color: {c.Color}" : "";
            var pillAttr = new Label
            {
                Text = attrText,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = AmberPillBg,
                ForeColor = AmberText,
                Location = new Point(18, 206),
                AutoSize = true,
                Padding = new Padding(8, 3, 8, 3)
            };
            ApplyRoundedRegion(pillAttr, 8);

            var pillVacc = new Label
            {
                Text = "Vaccinated",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = GreenPillBg,
                ForeColor = GreenLeaf,
                Location = new Point(pillAttr.Right + 10, 206),
                AutoSize = true,
                Padding = new Padding(8, 3, 8, 3)
            };
            ApplyRoundedRegion(pillVacc, 8);

            var lblNotes = new Label
            {
                Text = pet.HealthNotes,
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.DimGray,
                Location = new Point(18, 238),
                Size = new Size(338, 46)
            };

            var btnView = new Button
            {
                Text = "View Profile",
                Location = new Point(18, 298),
                Size = new Size(162, 38),
                BackColor = Color.White,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnView.FlatAppearance.BorderColor = BorderWarm;
            btnView.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnView, 10);
            btnView.Click += (_, _) => ShowPetProfileModal(pet);

            var btnAdopt = new Button
            {
                Text = isAvail ? $"♡  Adopt {pet.Name}" : (isCare ? "Under Care" : "Adopted"),
                Location = new Point(192, 298),
                Size = new Size(164, 38),
                BackColor = isAvail ? Orange : ColorTranslator.FromHtml("#E6E7EB"),
                ForeColor = isAvail ? DarkText : Color.Gray,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Enabled = isAvail,
                Cursor = isAvail ? Cursors.Hand : Cursors.Default
            };
            btnAdopt.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnAdopt, 10);
            btnAdopt.Click += (_, _) => ShowAdoptionApplication(pet);

            card.Controls.AddRange(new Control[]
            {
                topVisual, lblName, pillAgeGender, lblBreed, pillAttr, pillVacc, lblNotes, btnView, btnAdopt
            });
            return card;
        }

        private void RenderRequests()
        {
            _contentHost.Controls.Clear();
            var allAnimals = _manager.GetAllAnimals();
            var myAdoptions = GetAdoptionsForCurrentUser();
            var hero = BuildHero(allAnimals.Count, myAdoptions.Count);

            var tableCard = new Panel
            {
                Location = new Point(36, 186),
                Size = new Size(1170, 520),
                BackColor = CardBg
            };
            ApplyRoundedRegion(tableCard, 14);
            tableCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, tableCard.ClientRectangle, 14, BorderWarm, 1);

            string currentUserName = UserSession.CurrentUser?.FullName ?? "your account";
            tableCard.Controls.Add(new Label
            {
                Text = "My Adoption Requests",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(26, 17),
                AutoSize = true
            });
            tableCard.Controls.Add(new Label
            {
                Text = $"Showing requests for {currentUserName} — track whether each pet request is Pending, Approved, or Completed.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(28, 50),
                AutoSize = true
            });

            var btnBack = new Button
            {
                Text = "← Back to Pet Gallery",
                Location = new Point(968, 24),
                Size = new Size(174, 36),
                BackColor = InputBg,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = BorderWarm;
            btnBack.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnBack, 10);
            btnBack.Click += (_, _) => ShowGalleryView();
            tableCard.Controls.Add(btnBack);

            var headerBar = new Panel
            {
                Location = new Point(26, 92),
                Size = new Size(1116, 38),
                BackColor = InputBg
            };
            headerBar.Controls.Add(new Label { Text = "TRANSACTION ID", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(16, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "ANIMAL", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(220, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "ADOPTER", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(540, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "DATE", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(790, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "STATUS", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(960, 11), AutoSize = true });
            tableCard.Controls.Add(headerBar);

            var rowsFlow = new FlowLayoutPanel
            {
                Location = new Point(26, 134),
                Size = new Size(1116, 360),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            if (myAdoptions.Count == 0)
            {
                rowsFlow.Controls.Add(new Label
                {
                    Text = "You haven't submitted any adoption requests yet. Click \"Adopt\" on any available dog or cat in the gallery to get started!",
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.DimGray,
                    Padding = new Padding(16, 24, 16, 0),
                    AutoSize = true
                });
            }
            else
            {
                foreach (var trx in myAdoptions)
                {
                    var animal = _manager.GetAnimalById(trx.AnimalId);
                    var row = new Panel { Size = new Size(1095, 68), BackColor = CardBg, Margin = new Padding(0) };
                    row.Paint += (_, e) =>
                    {
                        using var pen = new Pen(BorderWarm, 1);
                        e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                    };

                    row.Controls.Add(new Label { Text = trx.AdoptionId, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DarkText, Location = new Point(16, 23), AutoSize = true });

                    var badge = new Label
                    {
                        Text = animal is Cat ? "🐈" : "🐕",
                        Font = new Font("Segoe UI Emoji", 14),
                        BackColor = CardHeaderCream,
                        Location = new Point(220, 15),
                        Size = new Size(38, 38),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    ApplyRoundedRegion(badge, 8);

                    row.Controls.Add(badge);
                    row.Controls.Add(new Label { Text = trx.AnimalName, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DarkText, Location = new Point(268, 14), AutoSize = true });
                    row.Controls.Add(new Label { Text = animal?.Breed ?? trx.AnimalId, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray, Location = new Point(268, 35), AutoSize = true });
                    row.Controls.Add(new Label { Text = trx.AdopterName, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DarkText, Location = new Point(540, 14), AutoSize = true });
                    row.Controls.Add(new Label { Text = trx.AdopterContact, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray, Location = new Point(540, 35), AutoSize = true });
                    row.Controls.Add(new Label { Text = trx.AdoptionDate.ToString("yyyy-MM-dd"), Font = new Font("Segoe UI", 9.5f), ForeColor = Color.DimGray, Location = new Point(790, 23), AutoSize = true });

                    bool isCompleted = trx.Status == AdoptionStatus.Completed;
                    bool isApproved = trx.Status == AdoptionStatus.Approved;
                    bool isCancelled = trx.Status == AdoptionStatus.Cancelled;
                    var pillStatus = new Label
                    {
                        Text = $"• {trx.Status}",
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        BackColor = isCompleted ? GreenPillBg : isCancelled ? InputBg : AmberPillBg,
                        ForeColor = isCompleted ? GreenLeaf : isCancelled ? Color.DimGray : (isApproved ? GreenLeaf : AmberText),
                        Location = new Point(960, 20),
                        Size = new Size(106, 26),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    ApplyRoundedRegion(pillStatus, 12);
                    row.Controls.Add(pillStatus);

                    rowsFlow.Controls.Add(row);
                }
            }

            tableCard.Controls.Add(rowsFlow);
            _contentHost.Controls.AddRange(new Control[] { hero, tableCard });
        }

        private void RenderAdoptionForm(Animal? preselected)
        {
            _contentHost.Controls.Clear();
            var available = _manager.GetAllAnimals().Where(a => a.IsAvailable()).ToList();

            var formCard = new Panel { Location = new Point(36, 20), Size = new Size(640, 575), BackColor = CardBg };
            ApplyRoundedRegion(formCard, 14);
            formCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, formCard.ClientRectangle, 14, BorderWarm, 1);

            var btnBack = new Button
            {
                Text = "← Back to Gallery",
                Location = new Point(470, 22),
                Size = new Size(142, 34),
                BackColor = InputBg,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnBack, 10);
            btnBack.Click += (_, _) => ShowGalleryView();
            formCard.Controls.Add(btnBack);

            formCard.Controls.Add(new Label { Text = "Adoption Application", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 20), AutoSize = true });
            formCard.Controls.Add(new Label { Text = "Complete your adopter profile below.", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, Location = new Point(26, 60), Size = new Size(580, 34) });

            var cboPet = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(26, 120), Width = 586, Font = new Font("Segoe UI", 10) };
            foreach (var a in available) cboPet.Items.Add(new ComboItem($"{a.Name} ({a.GetAnimalType()} / {a.Breed})", a.AnimalId));
            if (cboPet.Items.Count > 0)
            {
                int idx = preselected != null ? available.FindIndex(a => a.AnimalId == preselected.AnimalId) : 0;
                cboPet.SelectedIndex = idx >= 0 ? idx : 0;
            }

            var current = UserSession.CurrentUser;
            var txtName = AddFormField(formCard, "Full Name *", 165, current?.FullName ?? "");
            var txtPhone = AddFormField(formCard, "Contact Number *", 232, current?.ContactNumber ?? "");
            var txtAddress = AddFormField(formCard, "Complete Home Address *", 299, current?.Address ?? "");
            var txtNotes = AddFormField(formCard, "Home Environment / Notes (Optional)", 366, "");

            var btnSubmit = new Button
            {
                Text = "➤ Submit Adoption Application",
                Location = new Point(26, 455),
                Size = new Size(586, 46),
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnSubmit, 10);
            btnSubmit.Click += (_, _) =>
            {
                if (cboPet.SelectedItem is not ComboItem chosen ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Please select an available pet and complete all required fields.", "PawHaven", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var adopter = new Adopter
                {
                    UserId = current?.UserId,
                    FullName = txtName.Text,
                    ContactNumber = txtPhone.Text,
                    Address = txtAddress.Text
                };

                string trxId = _manager.SubmitAdoptionApplication(chosen.Value, adopter, txtNotes.Text);
                MessageBox.Show($"Your adoption application has been submitted successfully.\nTransaction ID: {trxId}\nStatus: Pending", "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowRequestsView();
            };

            formCard.Controls.Add(new Label { Text = "Select Available Pet *", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 98), AutoSize = true });
            formCard.Controls.AddRange(new Control[] { cboPet, btnSubmit });
            _contentHost.Controls.Add(formCard);
        }

        private void ShowPetProfileModal(Animal pet)
        {
            using var modal = new Form
            {
                Text = $"{pet.GetAnimalType().ToUpper()} PROFILE — {pet.AnimalId}",
                Size = new Size(575, 375),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = CardBg
            };
            ApplyRoundedRegion(modal, 16);
            modal.Paint += (_, e) => DrawRoundedBorder(e.Graphics, modal.ClientRectangle, 16, BorderWarm, 1);

            var header = new Panel { Location = new Point(0, 0), Size = new Size(575, 46), BackColor = Olive };
            header.Controls.Add(new Label { Text = $"{pet.GetAnimalType().ToUpper()} PROFILE", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = ColorTranslator.FromHtml("#EEB03C"), Location = new Point(18, 13), AutoSize = true });

            var pillHeaderId = new Label { Text = pet.AnimalId, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.White, BackColor = OliveDark, Location = new Point(132, 11), Size = new Size(64, 24), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillHeaderId, 6);

            var btnCloseX = new Button { Text = "✕", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White, BackColor = Olive, FlatStyle = FlatStyle.Flat, Size = new Size(34, 34), Location = new Point(528, 6), Cursor = Cursors.Hand };
            btnCloseX.FlatAppearance.BorderSize = 0;
            btnCloseX.Click += (_, _) => modal.Close();
            header.Controls.AddRange(new Control[] { pillHeaderId, btnCloseX });

            var avatarBox = new Panel { Location = new Point(22, 64), Size = new Size(106, 106), BackColor = CardHeaderCream };
            ApplyRoundedRegion(avatarBox, 12);
            var profilePhoto = TryLoadPetBitmap(pet.PhotoPath);
            if (profilePhoto != null)
            {
                var pic = new PictureBox { Image = profilePhoto, SizeMode = PictureBoxSizeMode.StretchImage, Location = new Point(0, 0), Size = avatarBox.Size };
                pic.Disposed += (_, _) => profilePhoto.Dispose();
                avatarBox.Controls.Add(pic);
            }
            else
            {
                avatarBox.Controls.Add(new Label { Text = pet is Dog ? "🐕" : "🐈", Font = new Font("Segoe UI Emoji", 36), Location = new Point(20, 22), AutoSize = true });
            }

            var lblName = new Label { Text = pet.Name, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = DarkText, Location = new Point(144, 64), AutoSize = true };
            bool isAvail = pet.Status == AnimalStatus.Available;
            bool isCare = pet.Status == AnimalStatus.UnderCare;
            var pillStatus = new Label { Text = isAvail ? "• Available" : isCare ? "• Under Care" : "• Adopted", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), BackColor = isAvail ? GreenPillBg : isCare ? AmberPillBg : InputBg, ForeColor = isAvail ? GreenLeaf : isCare ? AmberText : Color.DimGray, Location = new Point(450, 70), Size = new Size(110, 24), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillStatus, 11);

            var lblBreed = new Label { Text = pet.Breed, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.DimGray, Location = new Point(146, 105), AutoSize = true };
            var pillAge = new Label { Text = $"Age: {FormatAnimalAge(pet, shortForm: true)}", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = DarkText, BackColor = InputBg, Location = new Point(146, 132), Size = new Size(88, 26), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillAge, 7);
            var pillGender = new Label { Text = $"Gender: {pet.Gender}", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = DarkText, BackColor = InputBg, Location = new Point(242, 132), Size = new Size(140, 26), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillGender, 7);

            string specLabel = pet is Dog d ? $"Size: {d.Size}" : $"Color: {((Cat)pet).Color}";
            var pillSpec = new Label { Text = specLabel, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = AmberText, BackColor = AmberPillBg, Location = new Point(146, 166), Size = new Size(150, 26), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillSpec, 7);

            var healthCard = new Panel { Location = new Point(22, 212), Size = new Size(530, 108), BackColor = ColorTranslator.FromHtml("#FAF7F0") };
            ApplyRoundedRegion(healthCard, 12);
            healthCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, healthCard.ClientRectangle, 12, BorderWarm, 1);
            healthCard.Controls.Add(new Label { Text = "🩺  HEALTH & CARE NOTES", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GreenLeaf, Location = new Point(16, 12), AutoSize = true });
            healthCard.Controls.Add(new Label { Text = pet.HealthNotes, Font = new Font("Segoe UI", 9.2f), ForeColor = DarkText, Location = new Point(18, 36), Size = new Size(494, 38) });
            healthCard.Controls.Add(new Label { Text = $"Date Admitted: {pet.DateAdmitted:yyyy-MM-dd}", Font = new Font("Segoe UI", 8.2f), ForeColor = Color.DimGray, Location = new Point(18, 78), AutoSize = true });

            var btnClose = new Button { Text = "Close", Location = new Point(476, 328), Size = new Size(76, 36), BackColor = InputBg, ForeColor = DarkText, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderColor = BorderWarm;
            btnClose.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnClose, 8);
            btnClose.Click += (_, _) => modal.Close();

            modal.Controls.AddRange(new Control[] { header, avatarBox, lblName, pillStatus, lblBreed, pillAge, pillGender, pillSpec, healthCard, btnClose });
            modal.ShowDialog(this);
        }

        private static TextBox AddFormField(Panel parent, string label, int top, string initial)
        {
            parent.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, top), AutoSize = true });
            var txt = new TextBox { Text = initial, Location = new Point(26, top + 20), Width = parent.Width - 52, BackColor = InputBg, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            parent.Controls.Add(txt);
            return txt;
        }

        private static void ApplyCircularClip(PictureBox pb)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            using var path = CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius);
            control.Region = new Region(path);
        }

        private static void DrawRoundedBorder(Graphics g, Rectangle bounds, int radius, Color color, float width)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using var path = CreateRoundedPath(rect, radius);
            using var pen = new Pen(color, width);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed record ComboItem(string Label, string Value)
        {
            public override string ToString() => Label;
        }
    }
}
