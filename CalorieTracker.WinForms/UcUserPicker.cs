using CalorieTracker.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalorieTracker.WinForms
{
    public partial class UcUserPicker : UserControl
    {
        public UcUserPicker()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadUsers();
        }

        private void LoadUsers()
        {
            using var context = DbContextFactory.Create();
            var service = new UserService(context);

            var users = service.GetUsers()
                .Select(u => new { u.UserId, u.FullName })
                .ToList();

            lstUsers.DataSource = users;
            lstUsers.DisplayMember = "FullName";
            lstUsers.ValueMember = "UserId";

            if (users.Count > 0)
                lstUsers.SelectedIndex = 0;
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir kullanıcı seç.");
                return;
            }

            int userId = Convert.ToInt32(lstUsers.SelectedValue);

            FrmMain.Instance.SetCurrentUser(userId);
            FrmMain.Instance.LoadControl(new UcDashboard());
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

            FrmMain.Instance.LoadControl(new UcAddUser());
        }

        private void lstUsers_DoubleClick(object sender, EventArgs e)
        {
            btnContinue_Click(sender, e);
        }

        private void DeleteUser_Click(object sender, EventArgs e)
        {
            FrmMain.Instance.LoadControl(new UcDeleteUser());
        }

        private void UpdateUser_Click(object sender, EventArgs e)
        {
            FrmMain.Instance.LoadControl(new UcUpdateUser());
        }
    }
}
