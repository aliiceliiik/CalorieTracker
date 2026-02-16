using System;
using System.Linq;
using System.Windows.Forms;
using CalorieTracker.Business;

namespace CalorieTracker.WinForms
{
    public partial class FrmMain : Form
    {
        public static FrmMain Instance { get; private set; } = null!;
        public static int CurrentUserId { get; set; } = 1;
        public static event Action? UserChanged;


        public FrmMain()
        {
            InitializeComponent();
            Instance = this;
        }

        public void SetCurrentUser(int userId)
        {
            CurrentUserId = userId;
            RaiseUserChanged();
        }

        public void RaiseUserChanged()
        {
            UserChanged?.Invoke();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            LoadControl(new UcUserPicker());
        }

        public void LoadControl(UserControl control)
        {
            pnlContainer.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlContainer.Controls.Add(control);
            control.BringToFront();
        }

        private void btnDashboard_Click(object sender, EventArgs e) => LoadControl(new UcDashboard());
        private void btnAddActivity_Click(object sender, EventArgs e) => LoadControl(new UcAddActivity());
        private void btnHistory_Click(object sender, EventArgs e) => LoadControl(new UcHistory());
       





        private void btnKullaniciList_Click(object sender, EventArgs e) => LoadControl(new UcUserPicker());

        private void BtnActivities_Click(object sender, EventArgs e) => LoadControl(new UcActivitiesList());
       
    }
}
