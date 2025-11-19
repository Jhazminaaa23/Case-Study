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
using System.Data.SqlClient;

namespace It_Fits_Outfits
{
    public partial class frmCreate : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataReader rdr;

        public void SetConnection()
        {
            conn = new SqlConnection(@"Data Source = LAPTOP-9G362C6D\SQLEXPRESS; Initial Catalog = ItFitsOutfits; user ID = Jhaz; password = 12345678;");
        }
        public frmCreate()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            int age = DateTime.Now.Year - dtpAge.Value.Year;
            if (DateTime.Now < dtpAge.Value.AddYears(age))
            {
                age--;
            }

            if (age >= 18)
            {
                MessageBox.Show(txtCreateFullname.Text + " is Welcome");


                {
                    conn.Open();
                    string query = "INSERT INTO User_Account (fullname, age, address, email, password) VALUES (@fullname, @age, @address, @email, @password)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@fullname", txtCreateFullname.Text);
                    cmd.Parameters.AddWithValue("@age", dtpAge.Value);
                    cmd.Parameters.AddWithValue("@address", txtCreateAddress.Text);
                    cmd.Parameters.AddWithValue("@email", txtCreateEmail.Text);
                    cmd.Parameters.AddWithValue("@password", txtCreatePassword.Text);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    frmLogIn frmLogIn = new frmLogIn();
                    frmLogIn.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show(txtCreateFullname.Text + " is underage");
            }
        }

        private void btnHave_Click(object sender, EventArgs e)
        {
            frmLogIn frmLogIn = new frmLogIn();
            frmLogIn.ShowDialog();
        }

        private void linklabelLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLogIn frmLogIn = new frmLogIn();
            this.Hide();
            frmLogIn.ShowDialog();
        }

        private void frmCreate_Load(object sender, EventArgs e)
        {
            SetConnection();
        }

        private void lblIntro_Click(object sender, EventArgs e)
        {

        }
    }
}
