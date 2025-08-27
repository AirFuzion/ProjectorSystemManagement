namespace ProjectorSystemManagement
{
    partial class ReservationList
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnDELETE = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReservation = new System.Windows.Forms.TextBox();
            this.btnL_DATA = new System.Windows.Forms.Button();
            this.btnACCEPT = new System.Windows.Forms.Button();
            this.btnDENY = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.comboProjector = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(18, 23);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(811, 317);
            this.dataGridView1.TabIndex = 28;
            // 
            // btnDELETE
            // 
            this.btnDELETE.BackColor = System.Drawing.Color.Firebrick;
            this.btnDELETE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDELETE.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDELETE.ForeColor = System.Drawing.Color.Transparent;
            this.btnDELETE.Location = new System.Drawing.Point(552, 540);
            this.btnDELETE.Name = "btnDELETE";
            this.btnDELETE.Size = new System.Drawing.Size(114, 39);
            this.btnDELETE.TabIndex = 36;
            this.btnDELETE.Text = "DELETE";
            this.btnDELETE.UseVisualStyleBackColor = false;
            this.btnDELETE.Click += new System.EventHandler(this.btnDELETE_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(274, 389);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 28);
            this.label1.TabIndex = 35;
            this.label1.Text = "Reservation ID";
            // 
            // txtReservation
            // 
            this.txtReservation.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReservation.Location = new System.Drawing.Point(279, 432);
            this.txtReservation.Name = "txtReservation";
            this.txtReservation.Size = new System.Drawing.Size(200, 32);
            this.txtReservation.TabIndex = 34;
            this.txtReservation.TextChanged += new System.EventHandler(this.txtReservation_TextChanged);
            // 
            // btnL_DATA
            // 
            this.btnL_DATA.BackColor = System.Drawing.Color.ForestGreen;
            this.btnL_DATA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnL_DATA.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnL_DATA.ForeColor = System.Drawing.Color.Transparent;
            this.btnL_DATA.Location = new System.Drawing.Point(552, 485);
            this.btnL_DATA.Name = "btnL_DATA";
            this.btnL_DATA.Size = new System.Drawing.Size(114, 40);
            this.btnL_DATA.TabIndex = 33;
            this.btnL_DATA.Text = "LOAD DATA";
            this.btnL_DATA.UseVisualStyleBackColor = false;
            this.btnL_DATA.Click += new System.EventHandler(this.btnL_DATA_Click);
            // 
            // btnACCEPT
            // 
            this.btnACCEPT.BackColor = System.Drawing.Color.ForestGreen;
            this.btnACCEPT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnACCEPT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnACCEPT.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnACCEPT.ForeColor = System.Drawing.Color.Transparent;
            this.btnACCEPT.Location = new System.Drawing.Point(325, 485);
            this.btnACCEPT.Name = "btnACCEPT";
            this.btnACCEPT.Size = new System.Drawing.Size(114, 40);
            this.btnACCEPT.TabIndex = 1;
            this.btnACCEPT.Text = "ACCEPT";
            this.btnACCEPT.UseVisualStyleBackColor = false;
            this.btnACCEPT.Click += new System.EventHandler(this.btnACCEPT_Click);
            // 
            // btnDENY
            // 
            this.btnDENY.BackColor = System.Drawing.Color.Firebrick;
            this.btnDENY.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDENY.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDENY.ForeColor = System.Drawing.Color.White;
            this.btnDENY.Location = new System.Drawing.Point(325, 540);
            this.btnDENY.Name = "btnDENY";
            this.btnDENY.Size = new System.Drawing.Size(114, 39);
            this.btnDENY.TabIndex = 0;
            this.btnDENY.Text = "DENY";
            this.btnDENY.UseVisualStyleBackColor = false;
            this.btnDENY.Click += new System.EventHandler(this.btnDENY_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(547, 389);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 28);
            this.label2.TabIndex = 37;
            this.label2.Text = "Projector";
            // 
            // comboProjector
            // 
            this.comboProjector.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboProjector.FormattingEnabled = true;
            this.comboProjector.Items.AddRange(new object[] {
            "P-001",
            "P-002",
            "P-003",
            "P-004",
            "P-005",
            "P-006",
            "NOT AVAILABLE"});
            this.comboProjector.Location = new System.Drawing.Point(519, 432);
            this.comboProjector.Name = "comboProjector";
            this.comboProjector.Size = new System.Drawing.Size(199, 33);
            this.comboProjector.TabIndex = 38;
            // 
            // ReservationList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProjectorSystemManagement.Properties.Resources.reservationlist2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.comboProjector);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnDELETE);
            this.Controls.Add(this.btnL_DATA);
            this.Controls.Add(this.txtReservation);
            this.Controls.Add(this.btnDENY);
            this.Controls.Add(this.btnACCEPT);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "ReservationList";
            this.Size = new System.Drawing.Size(847, 628);
            this.Load += new System.EventHandler(this.ReservationList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnACCEPT;
        private System.Windows.Forms.Button btnDENY;
        private System.Windows.Forms.Button btnL_DATA;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtReservation;
        private System.Windows.Forms.Button btnDELETE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboProjector;
    }
}
