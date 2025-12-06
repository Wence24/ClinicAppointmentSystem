using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace group3
{
    public partial class patients : Form
    {
        SqlConnection con = new SqlConnection(
           @"Server=.\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;"
       );
        public patients()
        {
            InitializeComponent();
        }

        private void LoadPatients()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM Patients";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void addP_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO Patients (FullName, Address, ContactNumber, DateOfBirth) VALUES (@name, @address, @contact, @dob)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", patientname.Text);
                cmd.Parameters.AddWithValue("@address", patientaddress.Text);
                cmd.Parameters.AddWithValue("@contact", patientcontact.Text);
                cmd.Parameters.AddWithValue("@dob", patientbirth.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Patient added successfully!");

                con.Close();
                LoadPatients(); // refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void clearP_Click(object sender, EventArgs e)
        {
            patientname.Clear();
            patientaddress.Clear();
            patientcontact.Clear();
            patientbirth.Value = DateTime.Now;
        }


        private void updateP_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientID"].Value);

                    con.Open();
                    string query = "UPDATE Patients SET FullName=@name, Address=@address, ContactNumber=@contact, DateOfBirth=@dob WHERE PatientID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", patientname.Text);
                    cmd.Parameters.AddWithValue("@address", patientaddress.Text);
                    cmd.Parameters.AddWithValue("@contact", patientcontact.Text);
                    cmd.Parameters.AddWithValue("@dob", patientbirth.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Patient updated successfully!");
                    con.Close();
                    LoadPatients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void deleteP_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientID"].Value);

                    con.Open();
                    string query = "DELETE FROM Patients WHERE PatientID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Patient deleted successfully!");
                    con.Close();
                    LoadPatients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void patientname_TextChanged(object sender, EventArgs e)
        {

        }

        private void patientaddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void patientcontact_TextChanged(object sender, EventArgs e)
        {

        }

        private void patientbirth_ValueChanged(object sender, EventArgs e)
        {

        }
        private void back1_Click(object sender, EventArgs e)
        {
            this.Close(); // closes Patients form
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                patientname.Text = row.Cells["FullName"].Value.ToString();
                patientaddress.Text = row.Cells["Address"].Value.ToString();
                patientcontact.Text = row.Cells["ContactNumber"].Value.ToString();
                patientbirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            }
        }


        private void patients_Load(object sender, EventArgs e)
        {
            LoadPatients();
        }
    }
}
