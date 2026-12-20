using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormAdminMain : Form
    {
        private enum CardIconType { Folder, Question, Exam, Chart, Users, Logout }

        private Button[] _sidebarNavs = Array.Empty<Button>();
        private bool _isNavigating = false;

        public FormAdminMain()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            ConfigureSidebar();
            ConfigureHeroBanner();
            ConfigureCards();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load -= FormAdminMain_Load;
            this.Load += FormAdminMain_Load;

            btnNavHome.Click -= btnNavHome_Click;
            btnNavHome.Click += btnNavHome_Click;

            btnNavTopics.Click -= btnTopics_Click;
            btnNavTopics.Click += btnTopics_Click;

            btnNavQuestions.Click -= btnQuestions_Click;
            btnNavQuestions.Click += btnQuestions_Click;

            btnNavExams.Click -= btnExams_Click;
            btnNavExams.Click += btnExams_Click;

            btnNavResults.Click -= btnResults_Click;
            btnNavResults.Click += btnResults_Click;

            btnNavUsers.Click -= btnUsers_Click;
            btnNavUsers.Click += btnUsers_Click;

            btnNavLogout.Click -= btnLogout_Click;
            btnNavLogout.Click += btnLogout_Click;

            btnTopics.Click -= btnTopics_Click;
            btnTopics.Click += btnTopics_Click;

            btnQuestions.Click -= btnQuestions_Click;
            btnQuestions.Click += btnQuestions_Click;

            btnExams.Click -= btnExams_Click;
            btnExams.Click += btnExams_Click;

            btnResults.Click -= btnResults_Click;
            btnResults.Click += btnResults_Click;

            btnUsers.Click -= btnUsers_Click;
            btnUsers.Click += btnUsers_Click;

            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void ConfigureSidebar()
        {
            pnlSidebar.Paint -= Sidebar_Paint;
            pnlSidebar.Paint += Sidebar_Paint;

            _sidebarNavs = new[]
            {
                btnNavHome, btnNavTopics, btnNavQuestions, btnNavExams, btnNavResults, btnNavUsers
            };

            SetActiveSidebarButton(btnNavHome);
            StyleLightSidebarButton(btnNavLogout, isLogout: true);
        }

        private void Sidebar_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(UiTheme.BorderLight, 1);
            e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
        }

        private void SetActiveSidebarButton(Button activeBtn)
        {
            foreach (var btn in _sidebarNavs)
            {
                bool active = btn == activeBtn;
                btn.Tag = active ? "active" : null;
                StyleLightSidebarButton(btn, isLogout: false);
            }
        }

        private void StyleLightSidebarButton(Button btn, bool isLogout)
        {
            bool active = Equals(btn.Tag, "active");

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(14, 0, 10, 0);
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular);

            if (isLogout)
            {
                btn.ForeColor = UiTheme.Primary;
                btn.BackColor = Color.White;
            }
            else if (active)
            {
                btn.ForeColor = Color.White;
                btn.BackColor = UiTheme.Primary;
            }
            else
            {
                btn.ForeColor = UiTheme.TextDark;
                btn.BackColor = Color.White;
            }

            btn.Resize -= SidebarButton_Resize;
            btn.Resize += SidebarButton_Resize;
            SidebarButton_Resize(btn, EventArgs.Empty);
        }

        private void SidebarButton_Resize(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Width <= 0 || btn.Height <= 0) return;
            using var path = CreateRoundedPath(new Rectangle(0, 0, btn.Width, btn.Height), 10);
            btn.Region = new Region(path);
        }

        private void ConfigureHeroBanner()
        {
            pnlHero.BackColor = Color.Transparent;
            pnlHero.Paint -= Hero_Paint;
            pnlHero.Paint += Hero_Paint;

            picGraduationCap.Paint -= GraduationCap_Paint;
            picGraduationCap.Paint += GraduationCap_Paint;
            picGraduationCap.Invalidate();
        }

        private void Hero_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, pnlHero.Width - 1, pnlHero.Height - 1);
            using var path = CreateRoundedPath(rect, 18);
            using var brush = new LinearGradientBrush(rect, UiTheme.PrimaryDark, UiTheme.Accent, LinearGradientMode.Horizontal);
            e.Graphics.FillPath(brush, path);

            using var glow = new SolidBrush(Color.FromArgb(24, 255, 255, 255));
            e.Graphics.FillEllipse(glow, pnlHero.Width - 220, -60, 230, 230);
        }

        private void GraduationCap_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.White, 3.2F) { LineJoin = LineJoin.Round };

            Point[] diamond =
            {
                new Point(43, 18),
                new Point(78, 36),
                new Point(43, 54),
                new Point(8, 36)
            };
            e.Graphics.DrawPolygon(pen, diamond);

            Point[] baseBand =
            {
                new Point(22, 46),
                new Point(22, 64),
                new Point(43, 73),
                new Point(64, 64),
                new Point(64, 46)
            };
            e.Graphics.DrawLines(pen, baseBand);
            e.Graphics.DrawLine(pen, 74, 38, 74, 64);
        }

        private void ConfigureCards()
        {
            BindCard(cardTopics, lblCardTopicsTitle, lblCardTopicsSub, CardIconType.Folder, isLogout: false, () => btnTopics_Click(null, EventArgs.Empty));
            BindCard(cardQuestions, lblCardQuestionsTitle, lblCardQuestionsSub, CardIconType.Question, isLogout: false, () => btnQuestions_Click(null, EventArgs.Empty));
            BindCard(cardExams, lblCardExamsTitle, lblCardExamsSub, CardIconType.Exam, isLogout: false, () => btnExams_Click(null, EventArgs.Empty));
            BindCard(cardResults, lblCardResultsTitle, lblCardResultsSub, CardIconType.Chart, isLogout: false, () => btnResults_Click(null, EventArgs.Empty));
            BindCard(cardUsers, lblCardUsersTitle, lblCardUsersSub, CardIconType.Users, isLogout: false, () => btnUsers_Click(null, EventArgs.Empty));
            BindCard(cardLogout, lblCardLogoutTitle, lblCardLogoutSub, CardIconType.Logout, isLogout: true, () => btnLogout_Click(null, EventArgs.Empty));
        }

        private void BindCard(Panel card, Label title, Label sub, CardIconType iconType, bool isLogout, Action onClick)
        {
            card.BackColor = Color.Transparent;
            card.Cursor = Cursors.Hand;
            card.Tag = (iconType, isLogout, false);

            card.Paint -= Card_Paint;
            card.Paint += Card_Paint;

            void ClickHandler(object? s, EventArgs e) => onClick();
            void EnterHandler(object? s, EventArgs e) { card.Tag = (iconType, isLogout, true); card.Invalidate(); }
            void LeaveHandler(object? s, EventArgs e) { card.Tag = (iconType, isLogout, false); card.Invalidate(); }

            card.Click += ClickHandler;
            title.Click += ClickHandler;
            sub.Click += ClickHandler;

            card.MouseEnter += EnterHandler;
            card.MouseLeave += LeaveHandler;
            title.MouseEnter += EnterHandler;
            sub.MouseEnter += EnterHandler;

            card.Resize += (s, e) => PositionCardLabels(card, title, sub);
            PositionCardLabels(card, title, sub);
        }

        private void PositionCardLabels(Panel card, Label title, Label sub)
        {
            int badgeBottom = 94;
            title.Location = new Point((card.Width - title.Width) / 2, badgeBottom + 14);
            sub.Location = new Point((card.Width - sub.Width) / 2, title.Bottom + 4);
        }

        private void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel card || card.Tag is not ValueTuple<CardIconType, bool, bool> state) return;
            var (iconType, isLogout, hovered) = state;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, card.Width - 4, card.Height - 4);
            using var path = CreateRoundedPath(rect, 18);

            if (isLogout)
            {
                using var bg = new SolidBrush(hovered ? UiTheme.PrimaryDark : UiTheme.Primary);
                e.Graphics.FillPath(bg, path);

                var circleRect = new Rectangle((card.Width - 64) / 2, 26, 64, 64);
                using var circleBrush = new SolidBrush(Color.FromArgb(45, 255, 255, 255));
                e.Graphics.FillEllipse(circleBrush, circleRect);
                DrawCardIcon(e.Graphics, iconType, circleRect, Color.White);
            }
            else
            {
                using var shadowPath = CreateRoundedPath(new Rectangle(3, 4, card.Width - 4, card.Height - 4), 18);
                using var shadowBrush = new SolidBrush(Color.FromArgb(16, 30, 41, 59));
                e.Graphics.FillPath(shadowBrush, shadowPath);

                using var bg = new SolidBrush(Color.White);
                e.Graphics.FillPath(bg, path);

                using var border = new Pen(hovered ? UiTheme.Primary : Color.FromArgb(241, 225, 225), hovered ? 1.5F : 1F);
                e.Graphics.DrawPath(border, path);

                var circleRect = new Rectangle((card.Width - 64) / 2, 26, 64, 64);
                using var circleBrush = new SolidBrush(Color.FromArgb(254, 235, 235));
                e.Graphics.FillEllipse(circleBrush, circleRect);
                DrawCardIcon(e.Graphics, iconType, circleRect, UiTheme.Primary);
            }
        }

        private void DrawCardIcon(Graphics g, CardIconType type, Rectangle bounds, Color color)
        {
            using var pen = new Pen(color, 2.4F) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            int cx = bounds.X + bounds.Width / 2;
            int cy = bounds.Y + bounds.Height / 2;

            switch (type)
            {
                case CardIconType.Folder:
                    g.DrawRectangle(pen, cx - 14, cy - 8, 28, 19);
                    g.DrawLine(pen, cx - 14, cy - 11, cx - 3, cy - 11);
                    break;
                case CardIconType.Question:
                    g.DrawEllipse(pen, cx - 13, cy - 13, 26, 26);
                    using (var f = new Font("Segoe UI", 13F, FontStyle.Bold))
                    using (var b = new SolidBrush(color))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("?", f, b, bounds, sf);
                    }
                    break;
                case CardIconType.Exam:
                    g.DrawRectangle(pen, cx - 11, cy - 13, 22, 26);
                    g.DrawLine(pen, cx - 6, cy - 5, cx + 6, cy - 5);
                    g.DrawLine(pen, cx - 6, cy + 1, cx + 6, cy + 1);
                    g.DrawLine(pen, cx - 6, cy + 7, cx + 2, cy + 7);
                    break;
                case CardIconType.Chart:
                    g.DrawLine(pen, cx - 11, cy + 11, cx + 11, cy + 11);
                    g.DrawLine(pen, cx - 7, cy + 11, cx - 7, cy + 1);
                    g.DrawLine(pen, cx, cy + 11, cx, cy - 9);
                    g.DrawLine(pen, cx + 7, cy + 11, cx + 7, cy - 3);
                    break;
                case CardIconType.Users:
                    g.DrawEllipse(pen, cx - 9, cy - 11, 10, 10);
                    g.DrawArc(pen, cx - 15, cy + 1, 22, 14, 180, 180);
                    g.DrawEllipse(pen, cx + 3, cy - 9, 8, 8);
                    break;
                case CardIconType.Logout:
                    g.DrawLine(pen, cx - 10, cy - 11, cx + 4, cy - 11);
                    g.DrawLine(pen, cx - 10, cy + 11, cx + 4, cy + 11);
                    g.DrawLine(pen, cx - 10, cy - 11, cx - 10, cy + 11);
                    g.DrawLine(pen, cx - 2, cy, cx + 13, cy);
                    g.DrawLine(pen, cx + 8, cy - 5, cx + 13, cy);
                    g.DrawLine(pen, cx + 8, cy + 5, cx + 13, cy);
                    break;
            }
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

        private void FormAdminMain_Load(object? sender, EventArgs e)
        {
            if (Session.CurrentUser != null && !string.IsNullOrWhiteSpace(Session.CurrentUser.Fullname))
            {
                lblWelcome.Text = $"Admin Control Panel - {Session.CurrentUser.Fullname}";
                this.Text = $"K A Taec - Admin - {Session.CurrentUser.Fullname}";
            }
        }

        private void NavigateToChild(Button navBtn, Func<Form> formFactory)
        {
            if (_isNavigating) return;
            _isNavigating = true;

            SetActiveSidebarButton(navBtn);

            try
            {
                using var childForm = formFactory();
                childForm.StartPosition = FormStartPosition.CenterParent;
                this.Hide();
                childForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở chức năng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isNavigating = false;
                SetActiveSidebarButton(btnNavHome);
                if (!this.IsDisposed)
                {
                    this.Show();
                    this.Activate();
                }
            }
        }

        private void btnNavHome_Click(object? sender, EventArgs e) => SetActiveSidebarButton(btnNavHome);
        private void btnTopics_Click(object? sender, EventArgs e) => NavigateToChild(btnNavTopics, () => new Form1());
        private void btnQuestions_Click(object? sender, EventArgs e) => NavigateToChild(btnNavQuestions, () => new FormQuestion());
        private void btnExams_Click(object? sender, EventArgs e) => NavigateToChild(btnNavExams, () => new FormExam());
        private void btnResults_Click(object? sender, EventArgs e) => NavigateToChild(btnNavResults, () => new FormAdminResult());
        private void btnUsers_Click(object? sender, EventArgs e) => NavigateToChild(btnNavUsers, () => new FormUser());

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (_isNavigating) return;
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
