using System;
using System.Linq;
using System.Windows.Forms;
using CalorieTracker.Business;

namespace CalorieTracker.WinForms
{
    public partial class UcUpdateUser : UserControl
    {
        public UcUpdateUser()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Gender combobox doldur (1 kere)
            if (cmbGender.Items.Count == 0)
            {
                cmbGender.Items.AddRange(new object[] { "Erkek", "Kız" });
                cmbGender.SelectedIndex = 0;
            }

            LoadCurrentUserToForm();
        }

        private void LoadCurrentUserToForm()
        {
            try
            {
                int userId = FrmMain.CurrentUserId; // sende static vardı

                using var context = DbContextFactory.Create();
                var service = new UserService(context);

                // Kullanıcıyı çek (UserService.GetUsers() sende vardı diye varsayıyorum)
                var user = service.GetUsers().FirstOrDefault(u => u.UserId == userId);

                if (user == null)
                {
                    MessageBox.Show("Kullanıcı bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                txtFullName.Text = user.FullName;
                nudAge.Value = user.Age;
                nudHeight.Value = (decimal)user.HeightCm;
                nudWeight.Value = (decimal)user.WeightKg;

                // Gender eşle
                if (!string.IsNullOrWhiteSpace(user.Gender))
                {
                    if (user.Gender.Trim().Equals("Erkek", StringComparison.OrdinalIgnoreCase))
                        cmbGender.SelectedItem = "Erkek";
                    else
                        cmbGender.SelectedItem = "Kız";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = FrmMain.CurrentUserId;

                string fullName = txtFullName.Text.Trim();
                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show("Ad Soyad boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullName.Focus();
                    return;
                }

                int age = (int)nudAge.Value;
                float heightCm = (float)nudHeight.Value;
                float weightKg = (float)nudWeight.Value;
                string gender = cmbGender.SelectedItem?.ToString() ?? "Erkek";

                using var context = DbContextFactory.Create();
                var service = new UserService(context);

                service.UpdateUser(userId, fullName, age, heightCm, weightKg, gender);

                MessageBox.Show("Kullanıcı bilgileri güncellendi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // İstersen diğer ekranlar yenilensin diye event fırlat
                FrmMain.Instance?.SetCurrentUser(userId); // sende Instance varsa
                // ya da: FrmMain.UserChanged?.Invoke(); (event private/public durumuna göre)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
