namespace CalorieTracker.WinForms
{
    partial class UcUpdateActivityType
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
            label1 = new Label();
            txtName = new TextBox();
            nudMet = new NumericUpDown();
            label2 = new Label();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMet).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 52);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 0;
            label1.Text = "Aktivite Adı";
            // 
            // txtName
            // 
            txtName.Location = new Point(187, 52);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // nudMet
            // 
            nudMet.Location = new Point(187, 96);
            nudMet.Name = "nudMet";
            nudMet.Size = new Size(150, 27);
            nudMet.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 103);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 3;
            label2.Text = "Met";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(187, 152);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // UcUpdateActivityType
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnUpdate);
            Controls.Add(label2);
            Controls.Add(nudMet);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "UcUpdateActivityType";
            Size = new Size(748, 412);
            ((System.ComponentModel.ISupportInitialize)nudMet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private NumericUpDown nudMet;
        private Label label2;
        private Button btnUpdate;
    }
}
