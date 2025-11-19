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

namespace It_Fits_Outfits
{
    public partial class frmLogIn : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataReader rdr;

        public void SetConnection()
        {
            conn = new SqlConnection(@"Data Source = LAPTOP-9G362C6D\SQLEXPRESS; Initial Catalog = ItFitsOutfits; user ID = Jhaz; password = 12345678;");
        }
        public frmLogIn()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLogEmail.Text) && !string.IsNullOrWhiteSpace(txtLogPassword.Text))
            {
                SetConnection();
                string query = "SELECT * FROM User_Account WHERE email = @username AND password = @password";

                try
                {
                    conn.Open();
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", txtLogEmail.Text);
                    cmd.Parameters.AddWithValue("@password", txtLogPassword.Text);

                    rdr = cmd.ExecuteReader();

                    if (rdr.HasRows)
                    {
                        frmUserProfile frmUserProfile = new frmUserProfile();
                        this.Hide();
                        frmUserProfile.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect email or password. Try again.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Failed");
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please enter both email and password.");
            }
        }


        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPassword.Checked == true)
            {
                txtLogPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtLogPassword.UseSystemPasswordChar = true;
            }
            {
            }
        }

        private void linklabelCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmCreate frmCreate = new frmCreate();
            frmCreate.ShowDialog();
        }

        private void frmLogIn_Load(object sender, EventArgs e)
        {
            SetConnection();
        }
    }
}

