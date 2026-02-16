using CalorieTracker.Business;
using CalorieTracker.Data.Entities;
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
    public partial class UcActivitiesList : UserControl
    {
        private int _selectedActivityTypeId = 0;
        public UcActivitiesList()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            LoadActivityTypes();

            lstActivityTypes.SelectedIndexChanged += lstActivityTypes_SelectedIndexChanged;
            btnDelete.Enabled = false; // seçim yokken kapalı
        }

        private void LoadActivityTypes()
        {
            using var context = DbContextFactory.Create();
            var service = new ActivityService(context);

            var list = service.GetActivityTypes()
                              .OrderBy(x => x.Name)
                              .ToList();

            lstActivityTypes.DataSource = list;
            lstActivityTypes.DisplayMember = "Name";
            lstActivityTypes.ValueMember = "ActivityTypeId";

            lstActivityTypes.ClearSelected();
            _selectedActivityTypeId = 0;
            btnDelete.Enabled = false;
        }

        private void lstActivityTypes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstActivityTypes.SelectedItem is ActivityType selected)
            {
                _selectedActivityTypeId = selected.ActivityTypeId;
                btnDelete.Enabled = true;
            }
            else
            {
                _selectedActivityTypeId = 0;
                btnDelete.Enabled = false;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedActivityTypeId <= 0)
                {
                    MessageBox.Show("Silmek için listeden bir aktivite seç.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selected = lstActivityTypes.SelectedItem as ActivityType;
                var name = selected?.Name ?? "Seçili Aktivite";

                var confirm = MessageBox.Show(
                    $"'{name}' aktivite türünü silmek istiyor musun?\nBu işlem geri alınamaz.",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                using var context = DbContextFactory.Create();
                var service = new ActivityService(context);

                service.DeleteActivityType(_selectedActivityTypeId);

                MessageBox.Show("Aktivite türü silindi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadActivityTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstActivityTypes.SelectedItem is not ActivityType selected)
            {
                MessageBox.Show("Güncellemek için listeden bir aktivite seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Update sayfasını seçili entity ile aç
            FrmMain.Instance.LoadControl(new UcUpdateActivityType(selected.ActivityTypeId, selected.Name, selected.Met));
        }

        private void btnAdd_Click(object sender, EventArgs e) => FrmMain.Instance.LoadControl(new UcAddActivity2());
        
    }
}
