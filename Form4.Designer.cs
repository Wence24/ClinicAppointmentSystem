namespace group3
{
    partial class appointments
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
            this.dga_listofappoint = new System.Windows.Forms.DataGridView();
            this.status = new System.Windows.Forms.ComboBox();
            this.appointmentdatetime = new System.Windows.Forms.DateTimePicker();
            this.selectdoctor = new System.Windows.Forms.ComboBox();
            this.clearA = new System.Windows.Forms.Button();
            this.addA = new System.Windows.Forms.Button();
            this.deleteA = new System.Windows.Forms.Button();
            this.updateA = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.selectpatient = new System.Windows.Forms.ComboBox();
            this.back3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dga_listofappoint)).BeginInit();
            this.SuspendLayout();
            // 
            // dga_listofappoint
            // 
            this.dga_listofappoint.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dga_listofappoint.Location = new System.Drawing.Point(75, 316);
            this.dga_listofappoint.Name = "dga_listofappoint";
            this.dga_listofappoint.Size = new System.Drawing.Size(641, 103);
            this.dga_listofappoint.TabIndex = 0;
            this.dga_listofappoint.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dga_listofappoint_CellContentClick);
            // 
            // status
            // 
            this.status.BackColor = System.Drawing.SystemColors.Info;
            this.status.FormattingEnabled = true;
            this.status.Items.AddRange(new object[] {
            "Scheduled",
            "Completed",
            "Cancelled"});
            this.status.Location = new System.Drawing.Point(203, 175);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(121, 21);
            this.status.TabIndex = 2;
            this.status.SelectedIndexChanged += new System.EventHandler(this.status_SelectedIndexChanged);
            // 
            // appointmentdatetime
            // 
            this.appointmentdatetime.Location = new System.Drawing.Point(505, 118);
            this.appointmentdatetime.Name = "appointmentdatetime";
            this.appointmentdatetime.Size = new System.Drawing.Size(200, 20);
            this.appointmentdatetime.TabIndex = 3;
            this.appointmentdatetime.ValueChanged += new System.EventHandler(this.appointmentdatetime_ValueChanged);
            // 
            // selectdoctor
            // 
            this.selectdoctor.BackColor = System.Drawing.Color.LightSkyBlue;
            this.selectdoctor.FormattingEnabled = true;
            this.selectdoctor.Location = new System.Drawing.Point(302, 117);
            this.selectdoctor.Name = "selectdoctor";
            this.selectdoctor.Size = new System.Drawing.Size(121, 21);
            this.selectdoctor.TabIndex = 4;
            this.selectdoctor.SelectedIndexChanged += new System.EventHandler(this.selectdoctor_SelectedIndexChanged);
            // 
            // clearA
            // 
            this.clearA.BackColor = System.Drawing.SystemColors.Info;
            this.clearA.Location = new System.Drawing.Point(390, 222);
            this.clearA.Name = "clearA";
            this.clearA.Size = new System.Drawing.Size(75, 23);
            this.clearA.TabIndex = 10;
            this.clearA.Text = "Clear";
            this.clearA.UseVisualStyleBackColor = false;
            this.clearA.Click += new System.EventHandler(this.clearA_Click);
            // 
            // addA
            // 
            this.addA.BackColor = System.Drawing.SystemColors.Info;
            this.addA.Location = new System.Drawing.Point(226, 219);
            this.addA.Name = "addA";
            this.addA.Size = new System.Drawing.Size(76, 28);
            this.addA.TabIndex = 9;
            this.addA.Text = "Add";
            this.addA.UseVisualStyleBackColor = false;
            this.addA.Click += new System.EventHandler(this.addA_Click);
            // 
            // deleteA
            // 
            this.deleteA.BackColor = System.Drawing.SystemColors.Info;
            this.deleteA.Location = new System.Drawing.Point(630, 224);
            this.deleteA.Name = "deleteA";
            this.deleteA.Size = new System.Drawing.Size(75, 23);
            this.deleteA.TabIndex = 12;
            this.deleteA.Text = "Delete";
            this.deleteA.UseVisualStyleBackColor = false;
            this.deleteA.Click += new System.EventHandler(this.deleteA_Click);
            // 
            // updateA
            // 
            this.updateA.BackColor = System.Drawing.SystemColors.Info;
            this.updateA.Location = new System.Drawing.Point(481, 222);
            this.updateA.Name = "updateA";
            this.updateA.Size = new System.Drawing.Size(75, 23);
            this.updateA.TabIndex = 11;
            this.updateA.Text = "Update";
            this.updateA.UseVisualStyleBackColor = false;
            this.updateA.Click += new System.EventHandler(this.updateA_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(322, 283);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "List of appointments";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(103, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 14;
            this.label2.Text = "Select Patient";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(299, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 17);
            this.label3.TabIndex = 15;
            this.label3.Text = "Select Doctor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(502, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(155, 16);
            this.label4.TabIndex = 16;
            this.label4.Text = "Appointment Date and Time";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(200, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 17);
            this.label5.TabIndex = 17;
            this.label5.Text = "Status";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(251, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(314, 32);
            this.label6.TabIndex = 18;
            this.label6.Text = "Appointments Form";
            // 
            // selectpatient
            // 
            this.selectpatient.BackColor = System.Drawing.Color.PeachPuff;
            this.selectpatient.FormattingEnabled = true;
            this.selectpatient.Location = new System.Drawing.Point(106, 121);
            this.selectpatient.Name = "selectpatient";
            this.selectpatient.Size = new System.Drawing.Size(121, 21);
            this.selectpatient.TabIndex = 19;
            this.selectpatient.SelectedIndexChanged += new System.EventHandler(this.selectpatient_SelectedIndexChanged);
            // 
            // back3
            // 
            this.back3.BackColor = System.Drawing.Color.Salmon;
            this.back3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back3.Location = new System.Drawing.Point(654, 35);
            this.back3.Name = "back3";
            this.back3.Size = new System.Drawing.Size(93, 23);
            this.back3.TabIndex = 20;
            this.back3.Text = "Dashboard";
            this.back3.UseVisualStyleBackColor = false;
            this.back3.Click += new System.EventHandler(this.back3_Click);
            // 
            // appointments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.back3);
            this.Controls.Add(this.selectpatient);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.deleteA);
            this.Controls.Add(this.updateA);
            this.Controls.Add(this.clearA);
            this.Controls.Add(this.addA);
            this.Controls.Add(this.selectdoctor);
            this.Controls.Add(this.appointmentdatetime);
            this.Controls.Add(this.status);
            this.Controls.Add(this.dga_listofappoint);
            this.Name = "appointments";
            this.Text = "appointments";
            this.Load += new System.EventHandler(this.appointments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dga_listofappoint)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dga_listofappoint;
        private System.Windows.Forms.ComboBox status;
        private System.Windows.Forms.DateTimePicker appointmentdatetime;
        private System.Windows.Forms.ComboBox selectdoctor;
        private System.Windows.Forms.Button clearA;
        private System.Windows.Forms.Button addA;
        private System.Windows.Forms.Button deleteA;
        private System.Windows.Forms.Button updateA;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox selectpatient;
        private System.Windows.Forms.Button back3;
    }
}