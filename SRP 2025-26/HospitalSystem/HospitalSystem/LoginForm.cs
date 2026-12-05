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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (OleDbConnection con = DbConnection.GetConnection())
            {
                
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND [Password]=@p";
                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                try
                {
                    con.Open();
                    int result = (int)cmd.ExecuteScalar();

                    if (result > 0)
                    {
                        MainMDI mainForm = new MainMDI(); 
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        ErrorLable.Text = "Invalid Username/Password";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }
    }
}
