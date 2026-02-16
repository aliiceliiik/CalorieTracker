namespace CalorieTracker.WinForms
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMenu = new Panel();
            btnKullaniciList = new Button();
            btnDashboard = new Button();
            btnAddActivity = new Button();
            btnHistory = new Button();
            pnlContainer = new Panel();
            BtnActivities = new Button();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(44, 62, 80);
            panelMenu.Controls.Add(BtnActivities);
            panelMenu.Controls.Add(btnKullaniciList);
            panelMenu.Controls.Add(btnDashboard);
            panelMenu.Controls.Add(btnAddActivity);
            panelMenu.Controls.Add(btnHistory);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 450);
            panelMenu.TabIndex = 1;
            // 
            // btnKullaniciList
            // 
            btnKullaniciList.Dock = DockStyle.Top;
            btnKullaniciList.FlatStyle = FlatStyle.Flat;
            btnKullaniciList.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnKullaniciList.ForeColor = Color.White;
            btnKullaniciList.Location = new Point(0, 150);
            btnKullaniciList.Name = "btnKullaniciList";
            btnKullaniciList.Size = new Size(220, 50);
            btnKullaniciList.TabIndex = 0;
            btnKullaniciList.Text = "Kullanıcı Listele";
            btnKullaniciList.UseVisualStyleBackColor = true;
            btnKullaniciList.Click += btnKullaniciList_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 100);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 50);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "🏠 Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnAddActivity
            // 
            btnAddActivity.Dock = DockStyle.Top;
            btnAddActivity.FlatStyle = FlatStyle.Flat;
            btnAddActivity.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddActivity.ForeColor = Color.White;
            btnAddActivity.Location = new Point(0, 50);
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size(220, 50);
            btnAddActivity.TabIndex = 1;
            btnAddActivity.Text = "➕ Kardiyo";
            btnAddActivity.UseVisualStyleBackColor = true;
            btnAddActivity.Click += btnAddActivity_Click;
            // 
            // btnHistory
            // 
            btnHistory.Dock = DockStyle.Top;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(0, 0);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(220, 50);
            btnHistory.TabIndex = 2;
            btnHistory.Text = "📋 Geçmiş";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.White;
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(220, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(580, 450);
            pnlContainer.TabIndex = 2;
            // 
            // BtnActivities
            // 
            BtnActivities.Dock = DockStyle.Top;
            BtnActivities.FlatStyle = FlatStyle.Flat;
            BtnActivities.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            BtnActivities.ForeColor = Color.White;
            BtnActivities.Location = new Point(0, 200);
            BtnActivities.Name = "BtnActivities";
            BtnActivities.Size = new Size(220, 50);
            BtnActivities.TabIndex = 3;
            BtnActivities.Text = "Aktivite Listele";
            BtnActivities.UseVisualStyleBackColor = true;
            BtnActivities.Click += BtnActivities_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContainer);
            Controls.Add(panelMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kalori Takip Uygulaması";
            WindowState = FormWindowState.Maximized;
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panelMenu;
        private Button btnDashboard;
        private Button btnHistory;
        private Button btnAddActivity;
        private Panel pnlContainer;
        private Button btnKullaniciList;
        private Button BtnActivities;
    }
}
