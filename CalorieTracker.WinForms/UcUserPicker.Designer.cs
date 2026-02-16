namespace CalorieTracker.WinForms
{
    partial class UcUserPicker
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
            lstUsers = new ListBox();
            label1 = new Label();
            btnContinue = new Button();
            btnAddUser = new Button();
            DeleteUser = new Button();
            UpdateUser = new Button();
            SuspendLayout();
            // 
            // lstUsers
            // 
            lstUsers.FormattingEnabled = true;
            lstUsers.ItemHeight = 20;
            lstUsers.Location = new Point(26, 80);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(381, 224);
            lstUsers.TabIndex = 0;
            lstUsers.Click += lstUsers_DoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 32);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 1;
            label1.Text = "Kullanıcı Seç";
            // 
            // btnContinue
            // 
            btnContinue.Location = new Point(430, 275);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(94, 29);
            btnContinue.TabIndex = 2;
            btnContinue.Text = "Devam Et";
            btnContinue.UseVisualStyleBackColor = true;
            btnContinue.Click += btnContinue_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(430, 205);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(143, 29);
            btnAddUser.TabIndex = 3;
            btnAddUser.Text = "Yeni Kullanıcı";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // DeleteUser
            // 
            DeleteUser.Location = new Point(430, 152);
            DeleteUser.Name = "DeleteUser";
            DeleteUser.Size = new Size(143, 29);
            DeleteUser.TabIndex = 5;
            DeleteUser.Text = "Kullanıcı Sil";
            DeleteUser.UseVisualStyleBackColor = true;
            DeleteUser.Click += DeleteUser_Click;
            // 
            // UpdateUser
            // 
            UpdateUser.Location = new Point(430, 240);
            UpdateUser.Name = "UpdateUser";
            UpdateUser.Size = new Size(143, 29);
            UpdateUser.TabIndex = 6;
            UpdateUser.Text = "Kullanıcı Güncelle";
            UpdateUser.UseVisualStyleBackColor = true;
            UpdateUser.Click += UpdateUser_Click;
            // 
            // UcUserPicker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(UpdateUser);
            Controls.Add(DeleteUser);
            Controls.Add(btnAddUser);
            Controls.Add(btnContinue);
            Controls.Add(label1);
            Controls.Add(lstUsers);
            Name = "UcUserPicker";
            Size = new Size(1500, 388);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstUsers;
        private Label label1;
        private Button btnContinue;
        private Button btnAddUser;
        private Button DeleteUser;
        private Button UpdateUser;
    }
}
