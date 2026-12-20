using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public static class UiTheme
    {
        // Bảng màu Đỏ đô - Trắng đồng bộ toàn app
        public static readonly Color BgMain = Color.FromArgb(249, 245, 245);
        public static readonly Color Surface = Color.White;
        public static readonly Color Primary = Color.FromArgb(185, 28, 28);
        public static readonly Color PrimaryDark = Color.FromArgb(153, 27, 27);
        public static readonly Color Accent = Color.FromArgb(220, 38, 38);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color SuccessDark = Color.FromArgb(21, 128, 61);
        public static readonly Color Danger = Color.FromArgb(127, 29, 29);
        public static readonly Color DangerDark = Color.FromArgb(99, 22, 22);
        public static readonly Color Secondary = Color.FromArgb(100, 116, 139);
        public static readonly Color SecondaryDark = Color.FromArgb(71, 85, 105);
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color BorderLight = Color.FromArgb(229, 231, 235);

        private static readonly HashSet<Control> StyledControls = new HashSet<Control>();
        private static readonly HashSet<Button> ThemeOptOutButtons = new HashSet<Button>();

        public static void OptOutButtonTheme(Button btn)
        {
            ThemeOptOutButtons.Add(btn);
            StyledControls.Add(btn);
        }

        public static Image? LoadAssetOrNull(string relativePath)
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (!File.Exists(fullPath)) return null;
            using var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var img = Image.FromStream(fs);
            return new Bitmap(img);
        }

        public static void Apply(Form form, string? headerTitle = null, string? headerSubtitle = null)
        {
            form.BackColor = BgMain;
            form.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            form.ForeColor = TextDark;
            form.DoubleBuffered(true);

            ApplyControls(form.Controls);

            if (!string.IsNullOrEmpty(headerTitle))
            {
                AddGradientHeader(form, headerTitle, headerSubtitle ?? "OEL_PMUD System");
            }
        }

        public static Panel CreateCrimsonSidebar(
            Form form,
            int width = 235,
            string brandTitle = "K A Taec",
            string subTitle = "ADMIN PORTAL")
        {
            var sidebar = new Panel
            {
                Name = "ui_admin_sidebar",
                Dock = DockStyle.Left,
                Width = width
            };

            sidebar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new LinearGradientBrush(
                    sidebar.ClientRectangle, PrimaryDark, Color.FromArgb(127, 29, 29), LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(brush, sidebar.ClientRectangle);

                using var glow = new SolidBrush(Color.FromArgb(26, 255, 255, 255));
                e.Graphics.FillEllipse(glow, -50, sidebar.Height - 170, 220, 220);
            };

            var picLogo = new PictureBox
            {
                Size = new Size(84, 84),
                Location = new Point((width - 84) / 2, 24),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = LoadAssetOrNull("Assets/Login.png")
            };

            var lblBrand = new Label
            {
                Text = brandTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(width - 20, 30),
                Location = new Point(10, 114)
            };

            var lblSub = new Label
            {
                Text = subTitle,
                ForeColor = Color.FromArgb(254, 202, 202),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(width - 20, 20),
                Location = new Point(10, 144)
            };

            sidebar.Controls.Add(lblSub);
            sidebar.Controls.Add(lblBrand);
            sidebar.Controls.Add(picLogo);
            return sidebar;
        }

        public static void StyleSidebarButton(Button btn, bool active = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(18, 0, 12, 0);
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);

            Color normalBg = Color.Transparent;
            Color activeBg = Color.FromArgb(220, 38, 38);
            Color hoverBg = Color.FromArgb(153, 27, 27);

            btn.Tag = active ? "active" : null;
            btn.BackColor = active ? activeBg : normalBg;
            btn.ForeColor = Color.White;

            if (!StyledControls.Contains(btn))
            {
                StyledControls.Add(btn);
                btn.MouseEnter += (s, e) => { if (!Equals(btn.Tag, "active")) btn.BackColor = hoverBg; };
                btn.MouseLeave += (s, e) => { btn.BackColor = Equals(btn.Tag, "active") ? activeBg : normalBg; };
                btn.Resize += (s, e) => SetRoundedRegion(btn, 10);
            }

            SetRoundedRegion(btn, 10);
        }

        public static Panel CreateHeroBanner(string title, string subtitle, string slogan)
        {
            var banner = new Panel
            {
                Name = "ui_hero_banner",
                Height = 156,
                Dock = DockStyle.Top
            };

            banner.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, banner.Width, banner.Height - 10);
                using var path = GetRoundedRectPath(rect, 14);
                using var brush = new LinearGradientBrush(rect, PrimaryDark, Accent, LinearGradientMode.Horizontal);
                e.Graphics.FillPath(brush, path);

                using var circle1 = new SolidBrush(Color.FromArgb(28, 255, 255, 255));
                using var circle2 = new SolidBrush(Color.FromArgb(18, 255, 255, 255));
                e.Graphics.FillEllipse(circle1, banner.Width - 210, -55, 240, 240);
                e.Graphics.FillEllipse(circle2, banner.Width - 110, 40, 180, 180);
            };

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 22)
            };

            var lblSub = new Label
            {
                Text = subtitle,
                ForeColor = Color.FromArgb(254, 226, 226),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(30, 66)
            };

            var lblSlogan = new Label
            {
                Text = slogan,
                ForeColor = Color.FromArgb(255, 241, 242),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(30, 102)
            };

            banner.Controls.Add(lblSlogan);
            banner.Controls.Add(lblSub);
            banner.Controls.Add(lblTitle);
            return banner;
        }

        private static void AddGradientHeader(Form form, string title, string subtitle)
        {
            if (form.Controls.ContainsKey("ui_header_panel")) return;

            int headerHeight = 64;
            foreach (Control c in form.Controls)
            {
                if (c.Dock == DockStyle.None)
                    c.Top += headerHeight;
            }
            form.Height += headerHeight;

            Panel header = new Panel
            {
                Name = "ui_header_panel",
                Dock = DockStyle.Top,
                Height = headerHeight,
                Padding = new Padding(20, 10, 20, 10)
            };

            header.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new LinearGradientBrush(
                    header.ClientRectangle, PrimaryDark, Accent, LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, header.ClientRectangle);

                using var pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1);
                e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 10)
            };

            Label lblSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(254, 226, 226),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(21, 38)
            };

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            form.Controls.Add(header);
            header.SendToBack();
        }

        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button btn) StyleButton(btn);
                else if (c is DataGridView dgv) StyleGrid(dgv);
                else if (c is TextBox tb) StyleTextBox(tb);
                else if (c is LinkLabel ll)
                {
                    ll.LinkColor = Primary;
                    ll.ActiveLinkColor = PrimaryDark;
                }
                else if (c is ComboBox cb)
                {
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Surface;
                    cb.ForeColor = TextDark;
                }
                else if (c is GroupBox gb)
                {
                    StyleGroupBox(gb);
                    ApplyControls(gb.Controls);
                }
                else if (c is TabControl tc)
                {
                    tc.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    foreach (TabPage page in tc.TabPages)
                    {
                        page.BackColor = Surface;
                        page.Padding = new Padding(8);
                        ApplyControls(page.Controls);
                    }
                }
                else if (c.HasChildren)
                {
                    ApplyControls(c.Controls);
                }
            }
        }

        private static void StyleButton(Button btn)
        {
            if (ThemeOptOutButtons.Contains(btn)) return;
            if (btn.Name.StartsWith("btnNav", StringComparison.OrdinalIgnoreCase)) return;
            if (StyledControls.Contains(btn)) return;
            StyledControls.Add(btn);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            string t = btn.Text.ToLowerInvariant();
            Color baseColor, hoverColor;

            if (t.Contains("delete") || t.Contains("xóa"))
            {
                baseColor = Danger;
                hoverColor = DangerDark;
            }
            else if (t.Contains("save") || t.Contains("lưu") || t.Contains("submit") || t.Contains("nộp"))
            {
                baseColor = Success;
                hoverColor = SuccessDark;
            }
            else if (t.Contains("clear") || t.Contains("quit") || t.Contains("back") || t.Contains("cancel") || t.Contains("thoát"))
            {
                baseColor = Secondary;
                hoverColor = SecondaryDark;
            }
            else
            {
                baseColor = Primary;
                hoverColor = PrimaryDark;
            }

            btn.BackColor = baseColor;
            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = baseColor;
            btn.MouseDown += (s, e) => btn.BackColor = ControlPaint.Dark(hoverColor, 0.1f);
            btn.MouseUp += (s, e) => btn.BackColor = hoverColor;

            btn.Resize += (s, e) => SetRoundedRegion(btn, 8);
            SetRoundedRegion(btn, 8);
        }

        private static void StyleTextBox(TextBox tb)
        {
            if (StyledControls.Contains(tb)) return;
            StyledControls.Add(tb);

            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Surface;
            tb.ForeColor = TextDark;

            tb.Enter += (s, e) => tb.BackColor = Color.FromArgb(254, 242, 242);
            tb.Leave += (s, e) => tb.BackColor = Surface;
        }

        private static void StyleGroupBox(GroupBox gb)
        {
            gb.BackColor = Surface;
            gb.ForeColor = Primary;
            gb.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gb.Paint -= GroupBox_Paint;
            gb.Paint += GroupBox_Paint;
        }

        private static void GroupBox_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not GroupBox gb) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(gb.Parent?.BackColor ?? BgMain);

            Rectangle cardRect = new Rectangle(0, 8, gb.Width - 1, gb.Height - 9);
            using var path = GetRoundedRectPath(cardRect, 8);
            using var bgBrush = new SolidBrush(Surface);
            using var borderPen = new Pen(BorderLight, 1);
            e.Graphics.FillPath(bgBrush, path);
            e.Graphics.DrawPath(borderPen, path);

            SizeF textSize = e.Graphics.MeasureString(gb.Text, gb.Font);
            Rectangle textBg = new Rectangle(12, 0, (int)textSize.Width + 8, (int)textSize.Height);
            using var brush = new SolidBrush(Surface);
            e.Graphics.FillRectangle(brush, textBg);

            TextRenderer.DrawText(e.Graphics, gb.Text, gb.Font, new Point(15, 0), Primary);
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Surface;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderLight;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToResizeRows = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor = Surface;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(254, 248, 248);
            dgv.RowTemplate.Height = 36;
        }

        public static void StyleStatCard(Panel panel, Color accentColor)
        {
            panel.BackColor = Surface;
            panel.Padding = new Padding(14);
            panel.Tag = accentColor;
            panel.Paint -= StatCard_Paint;
            panel.Paint += StatCard_Paint;
            panel.Invalidate();
        }

        private static void StatCard_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            Color accent = p.Tag is Color c ? c : Primary;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle shadowRect = new Rectangle(2, 2, p.Width - 3, p.Height - 3);
            using var shadowPath = GetRoundedRectPath(shadowRect, 8);
            using var shadowBrush = new SolidBrush(Color.FromArgb(20, 30, 41, 59));
            e.Graphics.FillPath(shadowBrush, shadowPath);

            Rectangle cardRect = new Rectangle(0, 0, p.Width - 3, p.Height - 3);
            using var path = GetRoundedRectPath(cardRect, 8);
            using var brush = new SolidBrush(Surface);
            using var pen = new Pen(BorderLight, 1);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);

            using var accentBrush = new SolidBrush(accent);
            e.Graphics.FillRectangle(accentBrush, 0, 8, 4, p.Height - 19);
        }

        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void SetRoundedRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var path = GetRoundedRectPath(new Rectangle(0, 0, c.Width, c.Height), radius);
            c.Region = new Region(path);
        }

        private static void DoubleBuffered(this Control control, bool enable)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            prop?.SetValue(control, enable, null);
        }
    }
}
