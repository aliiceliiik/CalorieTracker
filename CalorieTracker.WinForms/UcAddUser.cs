using CalorieTracker.Business;
using System;
using System.Windows.Forms;

namespace CalorieTracker.WinForms
{
    public partial class UcAddUser : UserControl
    {
        public UcAddUser()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

          
            if (cmbGender.Items.Count == 0)
            {
                cmbGender.Items.AddRange(new object[] { "Erkek", "Kız" });
                cmbGender.SelectedIndex = 0;
            }

         
            if (nudAge.Value == 0) nudAge.Value = 21;
            if (nudHeight.Value == 0) nudHeight.Value = 175;
            if (nudWeight.Value == 0) nudWeight.Value = 75;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Ad Soyad boş olamaz.");
                return;
            }

            using var context = DbContextFactory.Create();
            var service = new UserService(context);

            var user = service.AddUser(
                fullName: name,
                age: (int)nudAge.Value,
                heightCm: (double)nudHeight.Value,
                weightKg: (double)nudWeight.Value,
                gender: cmbGender.Text
            );

            MessageBox.Show("Kullanıcı eklendi ✅");

        
          
            FrmMain.Instance.LoadControl(new UcDashboard());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmMain.Instance.LoadControl(new UcDashboard());
        }
    }
}
