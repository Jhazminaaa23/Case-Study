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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace It_Fits_Outfits
{
    public partial class frmUserProfile : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataReader rdr;

        public void SetConnection()
        {
            conn = new SqlConnection(@"Data Source = LAPTOP-9G362C6D\SQLEXPRESS; Initial Catalog = ItFitsOutfits; user ID = Jhaz; password = 12345678;");
        }
        public frmUserProfile()
        {
            InitializeComponent();
        }

        private void btnUserSubmit_Click(object sender, EventArgs e)
        {
            int age = DateTime.Now.Year - dtpProfileAge.Value.Year;
            if (DateTime.Now < dtpProfileAge.Value.AddYears(age))
            {
                age--;
            }

            if (age >= 18)
            {
                frmCatalog frmCatalog = new frmCatalog();
                this.Hide();
                frmCatalog.ShowDialog();

                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("INSERT INTO User_Profile (body_shape, weight, height, age, gender) VALUES (@body_shape, @weight, @height, @age, @gender)", conn))
                    {
                        cmd.Parameters.AddWithValue("@body_shape", txtProfileBodyShape.Text);
                        cmd.Parameters.AddWithValue("@weight", txtProfileWeight.Text);
                        cmd.Parameters.AddWithValue("@height", txtProfileHeight.Text);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@gender", txtProfileGender.Text);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            else
            {
                MessageBox.Show("Underage please try again ", "Failed");
            }
        }

        private void frmUserProfile_Load(object sender, EventArgs e)
        {

        }

        private void lblUserProfileID_Click(object sender, EventArgs e)
        {

        }

        private void lblUserBodyShape_Click(object sender, EventArgs e)
        {

        }

        private void lblUserHeight_Click(object sender, EventArgs e)
        {

        }

        private void lblBodyChoices_Click(object sender, EventArgs e)
        {

        }

        private void lblUserWeight_Click(object sender, EventArgs e)
        {

        }

        private void lblUserAge_Click(object sender, EventArgs e)
        {

        }

        private void Gender_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    }

