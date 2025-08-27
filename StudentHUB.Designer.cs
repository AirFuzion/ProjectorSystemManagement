namespace ProjectorSystemManagement
{
    partial class StudentHUB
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
            this.logout = new System.Windows.Forms.Button();
            this.btnProjectorReserve = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // logout
            // 
            this.logout.BackColor = System.Drawing.Color.Transparent;
            this.logout.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.LogOut_Icon_removebg_preview;
            this.logout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.logout.FlatAppearance.BorderSize = 0;
            this.logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logout.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logout.ForeColor = System.Drawing.Color.Transparent;
            this.logout.Location = new System.Drawing.Point(21, 544);
            this.logout.Name = "logout";
            this.logout.Size = new System.Drawing.Size(60, 60);
            this.logout.TabIndex = 0;
            this.logout.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.logout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.logout.UseVisualStyleBackColor = false;
            this.logout.Click += new System.EventHandler(this.logout_Click);
            // 
            // btnProjectorReserve
            // 
            this.btnProjectorReserve.BackColor = System.Drawing.Color.Transparent;
            this.btnProjectorReserve.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnProjectorReserve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProjectorReserve.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProjectorReserve.ForeColor = System.Drawing.Color.Transparent;
            this.btnProjectorReserve.Image = global::ProjectorSystemManagement.Properties.Resources.reservation_removebg_preview;
            this.btnProjectorReserve.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnProjectorReserve.Location = new System.Drawing.Point(21, 396);
            this.btnProjectorReserve.Name = "btnProjectorReserve";
            this.btnProjectorReserve.Size = new System.Drawing.Size(169, 94);
            this.btnProjectorReserve.TabIndex = 4;
            this.btnProjectorReserve.Text = "Projector Reservation";
            this.btnProjectorReserve.UseVisualStyleBackColor = false;
            this.btnProjectorReserve.Click += new System.EventHandler(this.btnProjectorReserve_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(21, 287);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(169, 91);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(5, 238);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 22);
            this.label1.TabIndex = 2;
            this.label1.Text = "Welcome Student!";
            // 
            // panelMain
            // 
            this.panelMain.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.Seattle;
            this.panelMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelMain.Location = new System.Drawing.Point(206, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(847, 628);
            this.panelMain.TabIndex = 5;
            // 
            // StudentHUB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.Hub;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1054, 628);
            this.Controls.Add(this.btnProjectorReserve);
            this.Controls.Add(this.logout);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.btnDashboard);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StudentHUB";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StudentHUB";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.StudentHUB_FormClosing);
            this.Load += new System.EventHandler(this.StudentHUB_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnProjectorReserve;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button logout;
    }
}