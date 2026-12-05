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
    public partial class SearchBillForm : Form
    {
        int currentPatientID = 0;
        public SearchBillForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (OleDbConnection con = DbConnection.GetConnection())
            {
                con.Open();

                
                string query = "SELECT * FROM Patients WHERE PatientName LIKE ? OR Disease LIKE ? OR Phone LIKE ?";
                OleDbCommand cmd = new OleDbCommand(query, con);

                
                string searchValue = "%" + txtSearch.Text + "%";
                cmd.Parameters.AddWithValue("@p1", searchValue);
                cmd.Parameters.AddWithValue("@p2", searchValue);
                cmd.Parameters.AddWithValue("@p3", searchValue);

                try
                {
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        
                        currentPatientID = Convert.ToInt32(reader["PatientID"]);
                        

                        lblName.Text = reader["PatientName"].ToString();
                        lblDisease.Text = reader["Disease"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Patient not found.");
                        currentPatientID = 0; 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            if (currentPatientID == 0)
            {
                MessageBox.Show("Please search for a patient first.");
                return;
            }

            // --- 1. SMART LOGIC: Determine Status ---
            // If both Bill and Doctor are filled, Status is Completed. Otherwise, it stays Pending.
            string myStatus = "Pending";
            if (txtBill.Text != "" && txtDoctor.Text != "")
            {
                myStatus = "Completed";
            }
            // ----------------------------------------

            using (OleDbConnection con = DbConnection.GetConnection())
            {
                // We update Bill, Doctor, AND Status
                string query = "UPDATE Patients SET BillAmount=@amt, DoctorName=@doc, Status=@st WHERE PatientID=@id";
                OleDbCommand cmd = new OleDbCommand(query, con);

                // Handle the bill amount safely (if empty, treat as 0)
                decimal amount = 0;
                if (txtBill.Text != "") amount = Convert.ToDecimal(txtBill.Text);

                cmd.Parameters.AddWithValue("@amt", amount);
                cmd.Parameters.AddWithValue("@doc", txtDoctor.Text);
                cmd.Parameters.AddWithValue("@st", myStatus); // Saving the calculated status
                cmd.Parameters.AddWithValue("@id", currentPatientID);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving: " + ex.Message);
                    return;
                }
            }

            // Print logic
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            
            System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 18, FontStyle.Bold);
            System.Drawing.Font bodyFont = new System.Drawing.Font("Arial", 12, FontStyle.Regular);


            e.Graphics.DrawString("----------------CITY CLINIC INVOICE----------------", titleFont, Brushes.Black, 250, 50);


            e.Graphics.DrawString("Date          : " + DateTime.Now.ToString(), bodyFont, Brushes.Black, 50, 100);


            e.Graphics.DrawString("Patient Name  : " + lblName.Text, bodyFont, Brushes.Black, 50, 140);

            
            e.Graphics.DrawString("Doctor Name   : Dr. " + txtDoctor.Text, bodyFont, Brushes.Black, 50, 170);
            

            e.Graphics.DrawString("Disease/Issue : " + lblDisease.Text, bodyFont, Brushes.Black, 50, 200);


            e.Graphics.DrawString("------------------------------------------------", bodyFont, Brushes.Black, 50, 230);


            e.Graphics.DrawString("TOTAL BILL    : Rs. " + txtBill.Text, titleFont, Brushes.Black, 50, 260);


            e.Graphics.DrawString("Authorized Signature", bodyFont, Brushes.Black, 500, 400);
        }
    }
}
