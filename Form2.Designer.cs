namespace group3
{
    partial class patients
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.patientname = new System.Windows.Forms.TextBox();
            this.patientbirth = new System.Windows.Forms.DateTimePicker();
            this.patientaddress = new System.Windows.Forms.TextBox();
            this.patientcontact = new System.Windows.Forms.TextBox();
            this.addP = new System.Windows.Forms.Button();
            this.updateP = new System.Windows.Forms.Button();
            this.deleteP = new System.Windows.Forms.Button();
            this.clearP = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.back1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(58, 242);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(475, 131);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // patientname
            // 
            this.patientname.Location = new System.Drawing.Point(58, 96);
            this.patientname.Name = "patientname";
            this.patientname.Size = new System.Drawing.Size(158, 20);
            this.patientname.TabIndex = 1;
            this.patientname.TextChanged += new System.EventHandler(this.patientname_TextChanged);
            // 
            // patientbirth
            // 
            this.patientbirth.CalendarForeColor = System.Drawing.Color.PeachPuff;
            this.patientbirth.CalendarMonthBackground = System.Drawing.Color.PeachPuff;
            this.patientbirth.Location = new System.Drawing.Point(255, 96);
            this.patientbirth.Name = "patientbirth";
            this.patientbirth.Size = new System.Drawing.Size(207, 20);
            this.patientbirth.TabIndex = 2;
            this.patientbirth.ValueChanged += new System.EventHandler(this.patientbirth_ValueChanged);
            // 
            // patientaddress
            // 
            this.patientaddress.Location = new System.Drawing.Point(58, 165);
            this.patientaddress.Name = "patientaddress";
            this.patientaddress.Size = new System.Drawing.Size(158, 20);
            this.patientaddress.TabIndex = 3;
            this.patientaddress.TextChanged += new System.EventHandler(this.patientaddress_TextChanged);
            // 
            // patientcontact
            // 
            this.patientcontact.Location = new System.Drawing.Point(255, 165);
            this.patientcontact.Name = "patientcontact";
            this.patientcontact.Size = new System.Drawing.Size(158, 20);
            this.patientcontact.TabIndex = 4;
            this.patientcontact.TextChanged += new System.EventHandler(this.patientcontact_TextChanged);
            // 
            // addP
            // 
            this.addP.BackColor = System.Drawing.Color.PeachPuff;
            this.addP.Location = new System.Drawing.Point(457, 160);
            this.addP.Name = "addP";
            this.addP.Size = new System.Drawing.Size(76, 28);
            this.addP.TabIndex = 5;
            this.addP.Text = "Add";
            this.addP.UseVisualStyleBackColor = false;
            this.addP.Click += new System.EventHandler(this.addP_Click);
            // 
            // updateP
            // 
            this.updateP.BackColor = System.Drawing.Color.PeachPuff;
            this.updateP.Location = new System.Drawing.Point(58, 390);
            this.updateP.Name = "updateP";
            this.updateP.Size = new System.Drawing.Size(75, 23);
            this.updateP.TabIndex = 6;
            this.updateP.Text = "Update";
            this.updateP.UseVisualStyleBackColor = false;
            this.updateP.Click += new System.EventHandler(this.updateP_Click);
            // 
            // deleteP
            // 
            this.deleteP.BackColor = System.Drawing.Color.PeachPuff;
            this.deleteP.Location = new System.Drawing.Point(458, 390);
            this.deleteP.Name = "deleteP";
            this.deleteP.Size = new System.Drawing.Size(75, 23);
            this.deleteP.TabIndex = 7;
            this.deleteP.Text = "Delete";
            this.deleteP.UseVisualStyleBackColor = false;
            this.deleteP.Click += new System.EventHandler(this.deleteP_Click);
            // 
            // clearP
            // 
            this.clearP.BackColor = System.Drawing.Color.PeachPuff;
            this.clearP.Location = new System.Drawing.Point(570, 165);
            this.clearP.Name = "clearP";
            this.clearP.Size = new System.Drawing.Size(75, 23);
            this.clearP.TabIndex = 8;
            this.clearP.Text = "Clear";
            this.clearP.UseVisualStyleBackColor = false;
            this.clearP.Click += new System.EventHandler(this.clearP_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(55, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 17);
            this.label1.TabIndex = 9;
            this.label1.Text = "Patient Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(252, 188);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 17);
            this.label2.TabIndex = 10;
            this.label2.Text = "Contact Number";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(55, 188);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 17);
            this.label3.TabIndex = 11;
            this.label3.Text = "Address";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(252, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 17);
            this.label4.TabIndex = 12;
            this.label4.Text = "Date of Birth";
            // 
            // back1
            // 
            this.back1.BackColor = System.Drawing.Color.Salmon;
            this.back1.Location = new System.Drawing.Point(679, 40);
            this.back1.Name = "back1";
            this.back1.Size = new System.Drawing.Size(75, 23);
            this.back1.TabIndex = 13;
            this.back1.Text = "Back";
            this.back1.UseVisualStyleBackColor = false;
            this.back1.Click += new System.EventHandler(this.back1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(130, 29);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(226, 32);
            this.label5.TabIndex = 14;
            this.label5.Text = "Patients Form";
            // 
            // patients
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.back1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.clearP);
            this.Controls.Add(this.deleteP);
            this.Controls.Add(this.updateP);
            this.Controls.Add(this.addP);
            this.Controls.Add(this.patientcontact);
            this.Controls.Add(this.patientaddress);
            this.Controls.Add(this.patientbirth);
            this.Controls.Add(this.patientname);
            this.Controls.Add(this.dataGridView1);
            this.Name = "patients";
            this.Text = "patients";
            this.Load += new System.EventHandler(this.patients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox patientname;
        private System.Windows.Forms.DateTimePicker patientbirth;
        private System.Windows.Forms.TextBox patientaddress;
        private System.Windows.Forms.TextBox patientcontact;
        private System.Windows.Forms.Button addP;
        private System.Windows.Forms.Button updateP;
        private System.Windows.Forms.Button deleteP;
        private System.Windows.Forms.Button clearP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button back1;
        private System.Windows.Forms.Label label5;
    }
}