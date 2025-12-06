using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace group3
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void gotodoctors_Click(object sender, EventArgs e)
        {
            doctors doctorsForm = new doctors();
            this.Hide();
            doctorsForm.ShowDialog();
            this.Show();
        }

        private void gotopatients_Click(object sender, EventArgs e)
        {
            patients patientsForm = new patients();
            this.Hide();                // hide dashboard
            patientsForm.ShowDialog();  // open patients form
            this.Show();                // show dashboard again after closing
        }

        private void manageappoint_Click(object sender, EventArgs e)
        {
            appointments appointForm = new appointments();
            this.Hide();
            appointForm.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit(); // closes the whole application
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
