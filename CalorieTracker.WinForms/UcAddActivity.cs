using CalorieTracker.Business;
using System;
using System.Windows.Forms;

namespace CalorieTracker.WinForms
{
    public partial class UcAddActivity : UserControl
    {
        private ActivityService? _service;

        public UcAddActivity()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var context = DbContextFactory.Create();
            _service = new ActivityService(context);

            FrmMain.UserChanged += HandleUserChanged;

            LoadActivityTypes();
            ResetForm();
        }

        private void HandleUserChanged()
        {
            ResetForm();
        }

        private void LoadActivityTypes()
        {
            if (_service == null) return;

            var types = _service.GetActivityTypes();

            cmbActivityType.DataSource = types;
            cmbActivityType.DisplayMember = "Name";
            cmbActivityType.ValueMember = "ActivityTypeId";

            if (types.Count > 0)
                cmbActivityType.SelectedIndex = 0;
        }

        private void ResetForm()
        {
            nudDuration.Value = 30;
            dtpDate.Value = DateTime.Today;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_service == null) return;

            int userId = FrmMain.CurrentUserId;
            if (userId == 0)
            {
                MessageBox.Show("Önce kullanıcı seçin veya kullanıcı ekleyin.");
                return;
            }

            if (cmbActivityType.SelectedValue == null)
            {
                MessageBox.Show("Lütfen aktivite seçin.");
                return;
            }

            int activityTypeId = Convert.ToInt32(cmbActivityType.SelectedValue);
            int duration = (int)nudDuration.Value;
            DateTime date = dtpDate.Value.Date;

            _service.AddActivity(userId, activityTypeId, duration, date);

            MessageBox.Show("Aktivite kaydedildi ✅");

            ResetForm();

            // Kaydetince dashboard/history anında güncellensin istiyorsan:
            FrmMain.Instance.RaiseUserChanged();
        }

       




    }
}
