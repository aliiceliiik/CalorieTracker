namespace CalorieTracker.WinForms
{
    partial class UcAddActivity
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
            if (disposing && (components != null))
            {
                FrmMain.UserChanged -= HandleUserChanged;
                components.Dispose();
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
            cmbActivityType = new ComboBox();
            nudDuration = new NumericUpDown();
            dtpDate = new DateTimePicker();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            SuspendLayout();
            // 
            // cmbActivityType
            // 
            cmbActivityType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActivityType.FormattingEnabled = true;
            cmbActivityType.Items.AddRange(new object[] { "DropDownList" });
            cmbActivityType.Location = new Point(196, 109);
            cmbActivityType.Name = "cmbActivityType";
            cmbActivityType.Size = new Size(151, 28);
            cmbActivityType.TabIndex = 1;
            // 
            // nudDuration
            // 
            nudDuration.Location = new Point(197, 165);
            nudDuration.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(150, 27);
            nudDuration.TabIndex = 2;
            nudDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(196, 215);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(40, 276);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 4;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 117);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 5;
            label1.Text = "Aktivite Türü:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 172);
            label2.Name = "label2";
            label2.Size = new Size(98, 20);
            label2.TabIndex = 6;
            label2.Text = "Süre (dakika):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 222);
            label3.Name = "label3";
            label3.Size = new Size(101, 20);
            label3.TabIndex = 7;
            label3.Text = "Aktivite Tarihi:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(266, 17);
            label4.Name = "label4";
            label4.Size = new Size(118, 38);
            label4.TabIndex = 8;
            label4.Text = "Kardiyo";
            // 
            // UcAddActivity
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(dtpDate);
            Controls.Add(nudDuration);
            Controls.Add(cmbActivityType);
            Name = "UcAddActivity";
            Size = new Size(791, 344);
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbActivityType;
        private NumericUpDown nudDuration;
        private DateTimePicker dtpDate;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
