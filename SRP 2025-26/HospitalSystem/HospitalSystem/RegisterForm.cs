using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace HospitalSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (OleDbConnection con = DbConnection.GetConnection())
            {
                string query = "INSERT INTO Patients (PatientName, Phone, Age, Address, Disease, BillAmount, Status) VALUES (@nm, @ph, @ag, @ad, @dis, 0, 'Pending')";
                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue("@nm", txtName.Text);
                cmd.Parameters.AddWithValue("@ph", txtPhone.Text);
                cmd.Parameters.AddWithValue("@ag", Convert.ToInt32(txtAge.Text));
                cmd.Parameters.AddWithValue("@ad", txtAddress.Text);
                cmd.Parameters.AddWithValue("@dis", txtDisease.Text);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Patient Registered Successfully!");
                    txtName.Clear(); txtPhone.Clear(); txtAddress.Clear(); txtAge.Clear(); txtDisease.Clear();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }
    }
}
