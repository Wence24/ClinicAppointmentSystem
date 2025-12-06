using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace group3
{
    public partial class doctors : Form
    {
        SqlConnection con = new SqlConnection(
            @"Server=.\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;"

        );
        public doctors()
        {
            InitializeComponent();
        }
        private void LoadDoctors()
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Doctors", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            con.Close();
        }

        private void doctorname_TextChanged(object sender, EventArgs e)
        {

        }

        private void specialization_TextChanged(object sender, EventArgs e)
        {

        }

        private void doctorcontact_TextChanged(object sender, EventArgs e)
        {

        }

        private void addD_Click(object sender, EventArgs e)
        {
            if (doctorname.Text == "" || specialization.Text == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            string query = "INSERT INTO Doctors (FullName, Specialization, ContactNumber) VALUES (@FullName, @Spec, @Contact)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FullName", doctorname.Text);
            cmd.Parameters.AddWithValue("@Spec", specialization.Text);
            cmd.Parameters.AddWithValue("@Contact", doctorcontact.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Doctor Added Successfully!");
            LoadDoctors();
        }


        private void clearD_Click(object sender, EventArgs e)
        {
            doctorname.Text = "";
            specialization.Text = "";
            doctorcontact.Text = "";
        }


        private void updateD_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a doctor to update.");
                return;
            }

            int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["DoctorID"].Value);

            string query = "UPDATE Doctors SET FullName=@FullName, Specialization=@Spec, ContactNumber=@Contact WHERE DoctorID=@ID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FullName", doctorname.Text);
            cmd.Parameters.AddWithValue("@Spec", specialization.Text);
            cmd.Parameters.AddWithValue("@Contact", doctorcontact.Text);
            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Doctor Updated Successfully!");
            LoadDoctors();
        }


        private void deleteD_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a doctor to delete.");
                return;
            }

            int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["DoctorID"].Value);

            string query = "DELETE FROM Doctors WHERE DoctorID=@ID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Doctor Deleted Successfully!");
            LoadDoctors();
        }


        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
                doctorname.Text = row.Cells["FullName"].Value.ToString();
                specialization.Text = row.Cells["Specialization"].Value.ToString();
                doctorcontact.Text = row.Cells["ContactNumber"].Value.ToString();
            }
        }


        private void back2_Click(object sender, EventArgs e)
        {
            this.Close(); // closes Doctors form, dashboard will show again
        }


        private void doctors_Load(object sender, EventArgs e)
        {
            LoadDoctors();
        }
    }
}
