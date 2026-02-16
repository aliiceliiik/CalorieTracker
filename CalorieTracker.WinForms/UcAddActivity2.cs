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
    public partial class UcAddActivity2 : UserControl
    {
        public UcAddActivity2()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;

            btnAdd.Click += btnAdd_Click;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                double met = (double)nudMet.Value;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Aktivite adı boş olamaz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (met <= 0)
                {
                    MessageBox.Show("MET değeri 0'dan büyük olmalı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudMet.Focus();
                    return;
                }

                using var context = DbContextFactory.Create();
                var service = new ActivityService(context);

                service.AddActivityType(name, met);

                MessageBox.Show("Aktivite türü eklendi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Listeye geri dön
                FrmMain.Instance.LoadControl(new UcActivitiesList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
