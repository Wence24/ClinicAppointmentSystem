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
{1
    public partial class appointments : Form
    {
        SqlConnection con = new SqlConnection(
              @"Server=.\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;"
        );
        public appointments()
        {
            InitializeComponent();
        }
        private void LoadPatients()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT PatientID, FullName FROM Patients", con);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            selectpatient.DataSource = dt;
            selectpatient.DisplayMember = "FullName";
            selectpatient.ValueMember = "PatientID";
            con.Close();
        }

        private void LoadDoctors()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT DoctorID, FullName FROM Doctors", con);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            selectdoctor.DataSource = dt;
            selectdoctor.DisplayMember = "FullName";
            selectdoctor.ValueMember = "DoctorID";
            con.Close();
        }

        private void LoadAppointments()
        {
            con.Open();
            string query = @"SELECT A.AppointmentID, P.FullName AS Patient, D.FullName AS Doctor, 
                             A.AppointmentDateTime, A.Status
                             FROM Appointments A
                             JOIN Patients P ON A.PatientID = P.PatientID
                             JOIN Doctors D ON A.DoctorID = D.DoctorID";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dga_listofappoint.DataSource = dt;
            con.Close();
        }

        private void selectpatient_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void selectdoctor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void status_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void appointmentdatetime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void addA_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Appointments (PatientID, DoctorID, AppointmentDateTime, Status) " +
                           "VALUES (@PatientID, @DoctorID, @DateTime, @Status)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@PatientID", selectpatient.SelectedValue);
            cmd.Parameters.AddWithValue("@DoctorID", selectdoctor.SelectedValue);
            cmd.Parameters.AddWithValue("@DateTime", appointmentdatetime.Value);
            cmd.Parameters.AddWithValue("@Status", status.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Appointment Added Successfully!");
            LoadAppointments();
        }

        private void clearA_Click(object sender, EventArgs e)
        {
            selectpatient.SelectedIndex = -1;
            selectdoctor.SelectedIndex = -1;
            status.SelectedIndex = -1;
            appointmentdatetime.Value = DateTime.Now;
        }


        private void updateA_Click(object sender, EventArgs e)
        {
            if (dga_listofappoint.CurrentRow == null) return;

            int id = Convert.ToInt32(dga_listofappoint.CurrentRow.Cells["AppointmentID"].Value);

            string query = "UPDATE Appointments SET PatientID=@PatientID, DoctorID=@DoctorID, " +
                           "AppointmentDateTime=@DateTime, Status=@Status WHERE AppointmentID=@ID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@PatientID", selectpatient.SelectedValue);
            cmd.Parameters.AddWithValue("@DoctorID", selectdoctor.SelectedValue);
            cmd.Parameters.AddWithValue("@DateTime", appointmentdatetime.Value);
            cmd.Parameters.AddWithValue("@Status", status.Text);
            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Appointment Updated Successfully!");
            LoadAppointments();
        }


        private void deleteA_Click(object sender, EventArgs e)
        {
            if (dga_listofappoint.CurrentRow == null) return;

            int id = Convert.ToInt32(dga_listofappoint.CurrentRow.Cells["AppointmentID"].Value);

            string query = "DELETE FROM Appointments WHERE AppointmentID=@ID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Appointment Deleted Successfully!");
            LoadAppointments();
        }


        private void dga_listofappoint_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dga_listofappoint.Rows[e.RowIndex];
                selectpatient.Text = row.Cells["Patient"].Value.ToString();
                selectdoctor.Text = row.Cells["Doctor"].Value.ToString();
                appointmentdatetime.Value = Convert.ToDateTime(row.Cells["AppointmentDateTime"].Value);
                status.Text = row.Cells["Status"].Value.ToString();
            }
        }


        private void appointments_Load(object sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadAppointments();
        }

        private void back3_Click(object sender, EventArgs e)
        {
            this.Hide();  // hide appointments form
            dashboard dash = new dashboard();
            dash.ShowDialog();
            this.Close(); // close appointments form after dashboard closes
        }
    }
}
