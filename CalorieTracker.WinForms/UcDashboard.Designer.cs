using System.Windows.Forms.DataVisualization.Charting;

namespace CalorieTracker.WinForms
{
    partial class UcDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                

                if (components != null)
                {
                    FrmMain.UserChanged -= HandleUserChanged;
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series series1 = new Series();
            ChartArea chartArea2 = new ChartArea();
            Legend legend2 = new Legend();
            Series series2 = new Series();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            dgvLast7Days = new DataGridView();
            lblLast7DaysTitle = new Label();
            lblRecentTitle = new Label();
            dgvRecentLogs = new DataGridView();
            pbDailyGoal = new ProgressBar();
            lblGoalText = new Label();
            lblTodayCalories = new Label();
            lblWeekCalories = new Label();
            chartToday = new Chart();
            chartWeek = new Chart();
            ((System.ComponentModel.ISupportInitialize)dgvLast7Days).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentLogs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartToday).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartWeek).BeginInit();
            SuspendLayout();
            // 
            // dgvLast7Days
            // 
            dgvLast7Days.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLast7Days.Location = new Point(0, 54);
            dgvLast7Days.Name = "dgvLast7Days";
            dgvLast7Days.RowHeadersWidth = 51;
            dgvLast7Days.RowTemplate.Height = 29;
            dgvLast7Days.Size = new Size(390, 229);
            dgvLast7Days.TabIndex = 0;
            // 
            // lblLast7DaysTitle
            // 
            lblLast7DaysTitle.AutoSize = true;
            lblLast7DaysTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblLast7DaysTitle.Location = new Point(74, 11);
            lblLast7DaysTitle.Name = "lblLast7DaysTitle";
            lblLast7DaysTitle.Size = new Size(224, 31);
            lblLast7DaysTitle.TabIndex = 1;
            lblLast7DaysTitle.Text = "Son 7 Gün (Günlük)";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblRecentTitle.Location = new Point(114, 302);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(174, 31);
            lblRecentTitle.TabIndex = 3;
            lblRecentTitle.Text = "Son Aktiviteler";
            // 
            // dgvRecentLogs
            // 
            dgvRecentLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentLogs.Location = new Point(0, 350);
            dgvRecentLogs.Name = "dgvRecentLogs";
            dgvRecentLogs.RowHeadersWidth = 51;
            dgvRecentLogs.RowTemplate.Height = 29;
            dgvRecentLogs.Size = new Size(390, 199);
            dgvRecentLogs.TabIndex = 4;
            // 
            // pbDailyGoal
            // 
            pbDailyGoal.Location = new Point(776, 123);
            pbDailyGoal.Name = "pbDailyGoal";
            pbDailyGoal.Size = new Size(243, 29);
            pbDailyGoal.TabIndex = 5;
            // 
            // lblGoalText
            // 
            lblGoalText.AutoSize = true;
            lblGoalText.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblGoalText.Location = new Point(841, 54);
            lblGoalText.Name = "lblGoalText";
            lblGoalText.Size = new Size(180, 31);
            lblGoalText.TabIndex = 6;
            lblGoalText.Text = "0/500 kcal (%0)";
            // 
            // lblTodayCalories
            // 
            lblTodayCalories.AutoSize = true;
            lblTodayCalories.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblTodayCalories.Location = new Point(480, 302);
            lblTodayCalories.Name = "lblTodayCalories";
            lblTodayCalories.Size = new Size(238, 31);
            lblTodayCalories.TabIndex = 7;
            lblTodayCalories.Text = "Bugün Yakılan Kalori";
            lblTodayCalories.Click += lblTodayCalories_Click;
            // 
            // lblWeekCalories
            // 
            lblWeekCalories.AutoSize = true;
            lblWeekCalories.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblWeekCalories.Location = new Point(798, 302);
            lblWeekCalories.Name = "lblWeekCalories";
            lblWeekCalories.Size = new Size(254, 31);
            lblWeekCalories.TabIndex = 8;
            lblWeekCalories.Text = "Haftalık Yakılan Kalori";
            // 
            // chartToday
            // 
            chartArea1.Name = "ChartArea1";
            chartToday.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartToday.Legends.Add(legend1);
            chartToday.Location = new Point(418, 350);
            chartToday.Name = "chartToday";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartToday.Series.Add(series1);
            chartToday.Size = new Size(331, 199);
            chartToday.TabIndex = 9;
            chartToday.Text = "chart1";
            // 
            // chartWeek
            // 
            chartArea2.Name = "ChartArea1";
            chartWeek.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartWeek.Legends.Add(legend2);
            chartWeek.Location = new Point(776, 350);
            chartWeek.Name = "chartWeek";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartWeek.Series.Add(series2);
            chartWeek.Size = new Size(276, 199);
            chartWeek.TabIndex = 10;
            chartWeek.Text = "chart1";
            // 
            // UcDashboard
            // 
            Controls.Add(chartWeek);
            Controls.Add(chartToday);
            Controls.Add(lblWeekCalories);
            Controls.Add(lblTodayCalories);
            Controls.Add(lblGoalText);
            Controls.Add(pbDailyGoal);
            Controls.Add(dgvRecentLogs);
            Controls.Add(lblRecentTitle);
            Controls.Add(lblLast7DaysTitle);
            Controls.Add(dgvLast7Days);
            Name = "UcDashboard";
            Size = new Size(1149, 626);
            ((System.ComponentModel.ISupportInitialize)dgvLast7Days).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentLogs).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartToday).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartWeek).EndInit();
            ResumeLayout(false);
            PerformLayout();
            // 
            // UcDashboard
            // 

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridView dgvLast7Days;
        private Label lblLast7DaysTitle;
        private Label lblRecentTitle;
        private DataGridView dgvRecentLogs;
        private ProgressBar pbDailyGoal;
        private Label lblGoalText;
        private Label lblTodayCalories;
        private Label lblWeekCalories;
        private Chart chartToday;
        private Chart chartWeek;
    }
}
