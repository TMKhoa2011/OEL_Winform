using OEL_PMUD.BLL;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OEL_PMUD
{
    public partial class FormForgotPassword : Form
    {
        private readonly UserBLL _userBLL = new UserBLL();

        public FormForgotPassword()
        {
            InitializeComponent();

            UiTheme.OptOutButtonTheme(btnResetpassword);
            UiTheme.OptOutButtonTheme(btnBack);
            UiTheme.Apply(this);

            ConfigureBrandPanel();
            ConfigureInputs();
            StylePrimaryButton(btnResetpassword);
            StyleSecondaryButton(btnBack);
        }

        private void ConfigureBrandPanel()
        {
            var logo = UiTheme.LoadAssetOrNull("Assets/Login.png");
            if (logo != null)
            {
                picBrandLogo.Image = logo;
            }

            pnlLeftBrand.Paint -= BrandPanel_Paint;
            pnlLeftBrand.Paint += BrandPanel_Paint;
        }

        private void BrandPanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(
                pnlLeftBrand.ClientRectangle,
                UiTheme.PrimaryDark,
                Color.FromArgb(127, 29, 29),
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, pnlLeftBrand.ClientRectangle);
        }

        private void ConfigureInputs()
        {
            foreach (var tb in new[] { txtEmail, txtPhonenumber, txtNewpassword })
            {
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.BackColor = Color.White;
                tb.ForeColor = UiTheme.TextDark;
            }
        }

        private static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = UiTheme.Primary;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter -= Primary_Enter;
            btn.MouseLeave -= Primary_Leave;
            btn.Resize -= Button_Resize;

            btn.MouseEnter += Primary_Enter;
            btn.MouseLeave += Primary_Leave;
            btn.Resize += Button_Resize;
            Button_Resize(btn, EventArgs.Empty);
        }

        private static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = UiTheme.Secondary;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter -= Secondary_Enter;
            btn.MouseLeave -= Secondary_Leave;
            btn.Resize -= Button_Resize;

            btn.MouseEnter += Secondary_Enter;
            btn.MouseLeave += Secondary_Leave;
            btn.Resize += Button_Resize;
            Button_Resize(btn, EventArgs.Empty);
        }

        private static void Primary_Enter(object? sender, EventArgs e)
        {
            if (sender is Button b) b.BackColor = UiTheme.PrimaryDark;
        }

        private static void Primary_Leave(object? sender, EventArgs e)
        {
            if (sender is Button b) b.BackColor = UiTheme.Primary;
        }

        private static void Secondary_Enter(object? sender, EventArgs e)
        {
            if (sender is Button b) b.BackColor = UiTheme.SecondaryDark;
        }

        private static void Secondary_Leave(object? sender, EventArgs e)
        {
            if (sender is Button b) b.BackColor = UiTheme.Secondary;
        }

        private static void Button_Resize(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Width <= 0 || btn.Height <= 0) return;
            using var path = new GraphicsPath();
            int r = 10;
            int d = r * 2;
            var rect = new Rectangle(0, 0, btn.Width, btn.Height);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            btn.Region = new Region(path);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string phone = txtPhonenumber.Text.Trim();
            string newPassword = txtNewpassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please fill in all required fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool updated = _userBLL.ResetPassword(email, phone, newPassword);

                if (updated)
                {
                    MessageBox.Show("Password reset successful! You can now log in with your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No account found matching the provided Email and Phone number!", "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
