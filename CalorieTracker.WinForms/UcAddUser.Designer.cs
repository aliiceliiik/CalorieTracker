namespace CalorieTracker.WinForms
{
    partial class UcAddUser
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
            txtName = new TextBox();
            nudAge = new NumericUpDown();
            nudWeight = new NumericUpDown();
            cmbGender = new ComboBox();
            btnSave = new Button();
            btnBack = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            nudHeight = new NumericUpDown();
            labelheight = new Label();
            ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(172, 50);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 0;
            // 
            // nudAge
            // 
            nudAge.Location = new Point(173, 99);
            nudAge.Name = "nudAge";
            nudAge.Size = new Size(150, 27);
            nudAge.TabIndex = 1;
            // 
            // nudWeight
            // 
            nudWeight.Location = new Point(173, 195);
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(150, 27);
            nudWeight.TabIndex = 2;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(172, 245);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(151, 28);
            cmbGender.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(42, 306);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 4;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(172, 306);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 5;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 50);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 6;
            label1.Text = "Kullanıcı Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 106);
            label2.Name = "label2";
            label2.Size = new Size(30, 20);
            label2.TabIndex = 7;
            label2.Text = "Yaş";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 202);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 8;
            label3.Text = "Kilo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 253);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 9;
            label4.Text = "Cinsiyet";
            // 
            // nudHeight
            // 
            nudHeight.Location = new Point(172, 146);
            nudHeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudHeight.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Size = new Size(150, 27);
            nudHeight.TabIndex = 10;
            nudHeight.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // labelheight
            // 
            labelheight.AutoSize = true;
            labelheight.Location = new Point(42, 153);
            labelheight.Name = "labelheight";
            labelheight.Size = new Size(34, 20);
            labelheight.TabIndex = 11;
            labelheight.Text = "Boy";
            // 
            // UcAddUser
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
            Controls.Add(btnSave);
            Controls.Add(cmbGender);
            Controls.Add(nudWeight);
            Controls.Add(nudAge);
            Controls.Add(txtName);
            Name = "UcAddUser";
            Size = new Size(777, 364);
            ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private NumericUpDown nudAge;
        private NumericUpDown nudWeight;
        private ComboBox cmbGender;
        private Button btnSave;
        private Button btnBack;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown nudHeight;
        private Label labelheight;
    }
}
