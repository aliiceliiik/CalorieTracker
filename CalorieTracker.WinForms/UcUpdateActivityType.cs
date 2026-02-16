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
using System.Xml.Linq;

namespace CalorieTracker.WinForms
{
    public partial class UcUpdateActivityType : UserControl
    {
        private readonly int _id;
        public UcUpdateActivityType(int id, string name, double met)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;

            btnUpdate.Click += btnUpdate_Click;  

            _id = id;
            txtName.Text = name;
            nudMet.Value = (decimal)met;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                double met = (double)nudMet.Value;

                using var context = DbContextFactory.Create();
                var service = new ActivityService(context);

                service.UpdateActivityType(_id, name, met);

                MessageBox.Show("Aktivite türü güncellendi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

               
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
