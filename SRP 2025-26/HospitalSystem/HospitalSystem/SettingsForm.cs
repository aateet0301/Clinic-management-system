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
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (OleDbConnection con = DbConnection.GetConnection())
            {
                string query = "INSERT INTO Users (Username, [Password]) VALUES (@u, @p)";
                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Staff Added!");
                }
                catch { MessageBox.Show("Username likely already exists."); }
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            using (OleDbConnection con = DbConnection.GetConnection())
            {
                string query = "DELETE FROM Users WHERE Username=@u";
                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);

                try
                {
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0) MessageBox.Show("Staff Deleted.");
                    else MessageBox.Show("Staff not found.");
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {

        }

    }
}
