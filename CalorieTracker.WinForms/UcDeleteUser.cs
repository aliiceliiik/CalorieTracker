using System;
using System.Windows.Forms;
using CalorieTracker.Business;

namespace CalorieTracker.WinForms
{
    public partial class UcDeleteUser : UserControl
    {
        public UcDeleteUser()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = FrmMain.CurrentUserId;

                if (userId <= 0)
                {
                    MessageBox.Show("Silinecek kullanıcı seçilmedi.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    "Bu kullanıcıyı silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz!",
                    "Kullanıcı Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using var context = DbContextFactory.Create();
                var service = new UserService(context);

                service.DeleteUser(userId);

                MessageBox.Show("Kullanıcı başarıyla silindi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

             
                FrmMain.CurrentUserId = 0;

              
                var main = this.FindForm() as FrmMain;
                main?.LoadControl(new UcUserPicker());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
