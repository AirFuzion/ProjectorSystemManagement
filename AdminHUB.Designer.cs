namespace ProjectorSystemManagement
{
    partial class AdminHUB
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
            this.btnLogout = new System.Windows.Forms.Button();
            this.reservationList = new System.Windows.Forms.Button();
            this.adminDashboard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.LogOut_Icon_removebg_preview;
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Transparent;
            this.btnLogout.Location = new System.Drawing.Point(17, 556);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(60, 60);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "\r\n";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // reservationList
            // 
            this.reservationList.BackColor = System.Drawing.Color.Transparent;
            this.reservationList.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.reservationList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reservationList.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reservationList.ForeColor = System.Drawing.Color.White;
            this.reservationList.Location = new System.Drawing.Point(17, 392);
            this.reservationList.Name = "reservationList";
            this.reservationList.Size = new System.Drawing.Size(176, 102);
            this.reservationList.TabIndex = 4;
            this.reservationList.Text = "Reservation List";
            this.reservationList.UseVisualStyleBackColor = false;
            this.reservationList.Click += new System.EventHandler(this.reservationList_Click);
            // 
            // adminDashboard
            // 
            this.adminDashboard.BackColor = System.Drawing.Color.Transparent;
            this.adminDashboard.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.adminDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminDashboard.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminDashboard.ForeColor = System.Drawing.Color.Transparent;
            this.adminDashboard.Location = new System.Drawing.Point(17, 280);
            this.adminDashboard.Name = "adminDashboard";
            this.adminDashboard.Size = new System.Drawing.Size(176, 92);
            this.adminDashboard.TabIndex = 3;
            this.adminDashboard.Text = "Dashboard";
            this.adminDashboard.UseVisualStyleBackColor = false;
            this.adminDashboard.Click += new System.EventHandler(this.adminDashboard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(13, 235);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 22);
            this.label1.TabIndex = 2;
            this.label1.Text = "Welcome Admin!";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Transparent;
            this.panelMain.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.Seattle;
            this.panelMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelMain.Location = new System.Drawing.Point(208, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(847, 628);
            this.panelMain.TabIndex = 4;
            // 
            // AdminHUB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.adminhub;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1054, 628);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.reservationList);
            this.Controls.Add(this.adminDashboard);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminHUB";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminHUB";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminHUB_FormClosing);
            this.Load += new System.EventHandler(this.AdminHUB_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button reservationList;
        private System.Windows.Forms.Button adminDashboard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnLogout;
    }
}