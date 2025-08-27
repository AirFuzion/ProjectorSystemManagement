namespace ProjectorSystemManagement
{
    partial class StudentRegister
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentRegister));
            this.gender_info = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.BackToLogin = new System.Windows.Forms.Button();
            this.btnSaveInfo = new System.Windows.Forms.Button();
            this.show_c_password = new System.Windows.Forms.CheckBox();
            this.b_date = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_c_pass = new System.Windows.Forms.TextBox();
            this.txtstudentcode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // gender_info
            // 
            this.gender_info.FormattingEnabled = true;
            this.gender_info.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.gender_info.Location = new System.Drawing.Point(540, 213);
            this.gender_info.Name = "gender_info";
            this.gender_info.Size = new System.Drawing.Size(237, 24);
            this.gender_info.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(443, 215);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 22);
            this.label9.TabIndex = 19;
            this.label9.Text = "Gender:";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txtaddress
            // 
            this.txtaddress.Location = new System.Drawing.Point(186, 213);
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(181, 22);
            this.txtaddress.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(74, 211);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 22);
            this.label8.TabIndex = 17;
            this.label8.Text = "Address:";
            // 
            // txtemail
            // 
            this.txtemail.Location = new System.Drawing.Point(186, 175);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(181, 22);
            this.txtemail.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(102, 175);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 22);
            this.label7.TabIndex = 15;
            this.label7.Text = "Email:";
            // 
            // BackToLogin
            // 
            this.BackToLogin.BackColor = System.Drawing.Color.Transparent;
            this.BackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackToLogin.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackToLogin.ForeColor = System.Drawing.Color.Transparent;
            this.BackToLogin.Location = new System.Drawing.Point(25, 372);
            this.BackToLogin.Name = "BackToLogin";
            this.BackToLogin.Size = new System.Drawing.Size(169, 40);
            this.BackToLogin.TabIndex = 14;
            this.BackToLogin.Text = "Back to Login";
            this.BackToLogin.UseVisualStyleBackColor = false;
            this.BackToLogin.Click += new System.EventHandler(this.BackToLogin_Click);
            // 
            // btnSaveInfo
            // 
            this.btnSaveInfo.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveInfo.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveInfo.ForeColor = System.Drawing.Color.Transparent;
            this.btnSaveInfo.Location = new System.Drawing.Point(661, 372);
            this.btnSaveInfo.Name = "btnSaveInfo";
            this.btnSaveInfo.Size = new System.Drawing.Size(127, 40);
            this.btnSaveInfo.TabIndex = 13;
            this.btnSaveInfo.Text = "Save Info ";
            this.btnSaveInfo.UseVisualStyleBackColor = false;
            this.btnSaveInfo.Click += new System.EventHandler(this.btnSaveInfo_Click);
            // 
            // show_c_password
            // 
            this.show_c_password.AutoSize = true;
            this.show_c_password.BackColor = System.Drawing.Color.Transparent;
            this.show_c_password.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.show_c_password.ForeColor = System.Drawing.Color.Transparent;
            this.show_c_password.Location = new System.Drawing.Point(282, 329);
            this.show_c_password.Name = "show_c_password";
            this.show_c_password.Size = new System.Drawing.Size(221, 20);
            this.show_c_password.TabIndex = 12;
            this.show_c_password.Text = "Show Confirmed Password";
            this.show_c_password.UseVisualStyleBackColor = false;
            this.show_c_password.CheckedChanged += new System.EventHandler(this.show_c_password_CheckedChanged);
            // 
            // b_date
            // 
            this.b_date.Location = new System.Drawing.Point(540, 175);
            this.b_date.Name = "b_date";
            this.b_date.Size = new System.Drawing.Size(237, 22);
            this.b_date.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(435, 175);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 22);
            this.label6.TabIndex = 10;
            this.label6.Text = "Birthday:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(34, 301);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(227, 22);
            this.label5.TabIndex = 9;
            this.label5.Text = "Confirmed Password:";
            // 
            // txt_c_pass
            // 
            this.txt_c_pass.Location = new System.Drawing.Point(282, 301);
            this.txt_c_pass.Name = "txt_c_pass";
            this.txt_c_pass.Size = new System.Drawing.Size(365, 22);
            this.txt_c_pass.TabIndex = 8;
            this.txt_c_pass.UseSystemPasswordChar = true;
            this.txt_c_pass.TextChanged += new System.EventHandler(this.txt_c_pass_TextChanged);
            // 
            // txtstudentcode
            // 
            this.txtstudentcode.Location = new System.Drawing.Point(186, 141);
            this.txtstudentcode.Name = "txtstudentcode";
            this.txtstudentcode.Size = new System.Drawing.Size(181, 22);
            this.txtstudentcode.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(21, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(153, 22);
            this.label4.TabIndex = 5;
            this.label4.Text = "Student Code:";
            // 
            // txtpassword
            // 
            this.txtpassword.Location = new System.Drawing.Point(282, 265);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(365, 22);
            this.txtpassword.TabIndex = 4;
            this.txtpassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(145, 263);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 22);
            this.label3.TabIndex = 3;
            this.label3.Text = "Password:";
            // 
            // txtstudentname
            // 
            this.txtstudentname.Location = new System.Drawing.Point(540, 139);
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(237, 22);
            this.txtstudentname.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(373, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Student Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Verdana", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(301, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(346, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Registration";
            // 
            // StudentRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.b_date);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gender_info);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.show_c_password);
            this.Controls.Add(this.txtemail);
            this.Controls.Add(this.txtaddress);
            this.Controls.Add(this.txtstudentcode);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.BackToLogin);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnSaveInfo);
            this.Controls.Add(this.txt_c_pass);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Name = "StudentRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StudentRegister";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.StudentRegister_FormClosing);
            this.Load += new System.EventHandler(this.StudentRegister_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox gender_info;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button BackToLogin;
        private System.Windows.Forms.Button btnSaveInfo;
        private System.Windows.Forms.CheckBox show_c_password;
        private System.Windows.Forms.DateTimePicker b_date;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_c_pass;
        private System.Windows.Forms.TextBox txtstudentcode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}