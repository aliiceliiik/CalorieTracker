namespace CalorieTracker.WinForms
{
    partial class UcActivitiesList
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
            lstActivityTypes = new ListBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // lstActivityTypes
            // 
            lstActivityTypes.FormattingEnabled = true;
            lstActivityTypes.ItemHeight = 20;
            lstActivityTypes.Location = new Point(121, 45);
            lstActivityTypes.Name = "lstActivityTypes";
            lstActivityTypes.Size = new Size(214, 164);
            lstActivityTypes.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(394, 54);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(108, 29);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(394, 102);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(108, 29);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(394, 154);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(108, 27);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Yeni Aktivite";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // UcActivitiesList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(lstActivityTypes);
            Name = "UcActivitiesList";
            Size = new Size(755, 393);
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstActivityTypes;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
    }
}
