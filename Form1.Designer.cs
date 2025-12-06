namespace group3
{
    partial class dashboard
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
            this.label1 = new System.Windows.Forms.Label();
            this.gotodoctors = new System.Windows.Forms.Button();
            this.manageappoint = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.gotopatients = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(273, 80);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(487, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Clinic Appointment System";
            // 
            // gotodoctors
            // 
            this.gotodoctors.BackColor = System.Drawing.Color.SkyBlue;
            this.gotodoctors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gotodoctors.Location = new System.Drawing.Point(409, 238);
            this.gotodoctors.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gotodoctors.Name = "gotodoctors";
            this.gotodoctors.Size = new System.Drawing.Size(217, 44);
            this.gotodoctors.TabIndex = 2;
            this.gotodoctors.Text = "Manage Doctors";
            this.gotodoctors.UseVisualStyleBackColor = false;
            this.gotodoctors.Click += new System.EventHandler(this.gotodoctors_Click);
            // 
            // manageappoint
            // 
            this.manageappoint.BackColor = System.Drawing.SystemColors.Info;
            this.manageappoint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.manageappoint.Location = new System.Drawing.Point(388, 347);
            this.manageappoint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.manageappoint.Name = "manageappoint";
            this.manageappoint.Size = new System.Drawing.Size(261, 54);
            this.manageappoint.TabIndex = 3;
            this.manageappoint.Text = "Manage Appointments";
            this.manageappoint.UseVisualStyleBackColor = false;
            this.manageappoint.Click += new System.EventHandler(this.manageappoint_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Salmon;
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.Location = new System.Drawing.Point(868, 474);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 37);
            this.button4.TabIndex = 4;
            this.button4.Text = "EXIT";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // gotopatients
            // 
            this.gotopatients.BackColor = System.Drawing.Color.PeachPuff;
            this.gotopatients.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gotopatients.Location = new System.Drawing.Point(409, 165);
            this.gotopatients.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gotopatients.Name = "gotopatients";
            this.gotopatients.Size = new System.Drawing.Size(217, 44);
            this.gotopatients.TabIndex = 5;
            this.gotopatients.Text = "Manage Patients";
            this.gotopatients.UseVisualStyleBackColor = false;
            this.gotopatients.Click += new System.EventHandler(this.gotopatients_Click);
            // 
            // dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.gotopatients);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.manageappoint);
            this.Controls.Add(this.gotodoctors);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "dashboard";
            this.Text = "dashboard";
            this.Load += new System.EventHandler(this.dashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button gotodoctors;
        private System.Windows.Forms.Button manageappoint;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button gotopatients;
    }
}

