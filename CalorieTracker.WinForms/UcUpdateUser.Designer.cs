namespace CalorieTracker.WinForms
{
    partial class UcUpdateUser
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
            labelheight = new Label();
            nudHeight = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnBack = new Button();
            btnUpdate = new Button();
            cmbGender = new ComboBox();
            nudWeight = new NumericUpDown();
            nudAge = new NumericUpDown();
            txtFullName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
            SuspendLayout();
            // 
            // labelheight
            // 
            labelheight.AutoSize = true;
            labelheight.Location = new Point(54, 150);
            labelheight.Name = "labelheight";
            labelheight.Size = new Size(34, 20);
            labelheight.TabIndex = 23;
            labelheight.Text = "Boy";
            // 
            // nudHeight
            // 
            nudHeight.Location = new Point(184, 143);
            nudHeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudHeight.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Size = new Size(150, 27);
            nudHeight.TabIndex = 22;
            nudHeight.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(54, 250);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 21;
            label4.Text = "Cinsiyet";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 199);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 20;
            label3.Text = "Kilo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 103);
            label2.Name = "label2";
            label2.Size = new Size(30, 20);
            label2.TabIndex = 19;
            label2.Text = "Yaş";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 47);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 18;
            label1.Text = "Kullanıcı Ad";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(184, 303);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 17;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(54, 303);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(184, 242);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(151, 28);
            cmbGender.TabIndex = 15;
            // 
            // nudWeight
            // 
            nudWeight.Location = new Point(185, 192);
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(150, 27);
            nudWeight.TabIndex = 14;
            // 
            // nudAge
            // 
            nudAge.Location = new Point(185, 96);
            nudAge.Name = "nudAge";
            nudAge.Size = new Size(150, 27);
            nudAge.TabIndex = 13;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(184, 47);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(125, 27);
            txtFullName.TabIndex = 12;
            // 
            // UcUpdateUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelheight);
            Controls.Add(nudHeight);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(btnUpdate);
            Controls.Add(cmbGender);
            Controls.Add(nudWeight);
            Controls.Add(nudAge);
            Controls.Add(txtFullName);
            Name = "UcUpdateUser";
            Size = new Size(744, 378);
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelheight;
        private NumericUpDown nudHeight;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnBack;
        private Button btnUpdate;
        private ComboBox cmbGender;
        private NumericUpDown nudWeight;
        private NumericUpDown nudAge;
        private TextBox txtFullName;
    }
}
