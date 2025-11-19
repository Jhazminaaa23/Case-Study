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
    public partial class frmCatalog : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataReader rdr;

        public void SetConnection()
        {
            conn = new SqlConnection(@"Data Source = LAPTOP-9G362C6D\SQLEXPRESS; Initial Catalog = ItFitsOutfits; user ID = Jhaz; password = 12345678;");
        }

       
        public frmCatalog()
        {
            InitializeComponent();
            cmbPaymentMethod.Items.Add("Cash on Delivery");
            cmbPaymentMethod.Items.Add("Bank");
            cmbPaymentMethod.Items.Add("7 Evelyn");
            cmbPaymentMethod.SelectedIndex = 0;

            string paymentMethod = cmbPaymentMethod.SelectedItem.ToString();
        }

        private void frmCatalog_Load(object sender, EventArgs e)
        {
            SetConnection();
            dgvCart.ColumnCount = 6;

            dgvCart.Columns[0].Name = "ItemID";
            dgvCart.Columns[1].Name = "ItemName";
            dgvCart.Columns[2].Name = "Size";
            dgvCart.Columns[3].Name = "Price";
            dgvCart.Columns[4].Name = "Quantity";
            dgvCart.Columns[5].Name = "Total";

            dgvCart.Columns[3].DefaultCellStyle.Format = "0.00"; 
            dgvCart.Columns[5].DefaultCellStyle.Format = "0.00";
        }

        private void tabMenu_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 6789);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemID.Text = reader["itemid"].ToString();
                    txtItemName.Text = reader["itemname"].ToString();
                    txtItemSize.Text = reader["itemsize"].ToString();
                    txtItemPrice.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void txtItemQuantity_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtItemPrice.Text, out decimal price) &&
                    int.TryParse(txtItemQuantity.Text, out int qty))
            {
                txtTotal.Text = (price * qty).ToString("0.00");
            }
            else
            {
                txtTotal.Text = "0.00";
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtItemQuantity.Text, out int qty) && decimal.TryParse(txtItemPrice.Text, out decimal price))
            {
                decimal total = qty * price;

                dgvCart.Rows.Add(
                    txtItemID.Text,
                    txtItemName.Text,
                    txtItemSize.Text,
                    price.ToString("0.00"),
                    qty,
                    total.ToString("0.00")
                );

                MessageBox.Show("Item added to cart!");
                ClearAll();
            }
            else
            {
                MessageBox.Show("Please enter a valid quantity.");
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvCart.SelectedRows)
            {
                dgvCart.Rows.Remove(row);
            }
            CalculateCartTotal();
        }
        private void CalculateCartTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells["Total"].Value != null &&
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal rowTotal))
                {
                    grandTotal += rowTotal;
                }
            }

            txtTotalAmount.Text = grandTotal.ToString("0.00");
        }
        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            decimal totalAmount = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells["Total"].Value != null && decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal rowTotal))
                {
                    totalAmount += rowTotal;
                }
            }

            txtTotalAmount.Text = totalAmount.ToString("0.00");
            MessageBox.Show("Total amount to pay: ₱" + txtTotalAmount.Text, "Checkout Summary");
        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvCart.Columns["Quantity"].Index)
            {
                if (int.TryParse(dgvCart.Rows[e.RowIndex].Cells["Quantity"].Value.ToString(), out int qty) &&
                    decimal.TryParse(dgvCart.Rows[e.RowIndex].Cells["Price"].Value.ToString(), out decimal price))
                {
                    decimal total = qty * price;
                    dgvCart.Rows[e.RowIndex].Cells["Total"].Value = total.ToString("0.00");
                }
            }

            CalculateCartTotal(); 
        }

        private void picSkirt1_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 1122);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemID.Text = reader["itemid"].ToString();
                    txtItemName.Text = reader["itemname"].ToString();
                    txtItemSize.Text = reader["itemsize"].ToString();
                    txtItemPrice.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnUpdateOrder_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvCart.SelectedRows[0];

                if (int.TryParse(txtItemQuantity2.Text, out int qty) &&
                    decimal.TryParse(row.Cells["Price"].Value.ToString(), out decimal price))
                {
                    decimal total = qty * price;

                    row.Cells["Quantity"].Value = qty;
                    row.Cells["Total"].Value = total.ToString("0.00");

                    CalculateCartTotal();
                    MessageBox.Show("Cart item updated!");
                }
                else
                {
                    MessageBox.Show("Invalid quantity entered.");
                }
            }
        }
        

        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow selectedRow = dgvCart.Rows[e.RowIndex];

                txtItemID2.Text = selectedRow.Cells["ItemID"].Value.ToString();
                txtItemQuantity2.Text = selectedRow.Cells["Quantity"].Value.ToString();
            }
        }

        private void pcCover_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 7865);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemID.Text = reader["itemid"].ToString();
                    txtItemName.Text = reader["itemname"].ToString();
                    txtItemSize.Text = reader["itemsize"].ToString();
                    txtItemPrice.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcBow_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 6969);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemID.Text = reader["itemid"].ToString();
                    txtItemName.Text = reader["itemname"].ToString();
                    txtItemSize.Text = reader["itemsize"].ToString();
                    txtItemPrice.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 7684);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemID.Text = reader["itemid"].ToString();
                    txtItemName.Text = reader["itemname"].ToString();
                    txtItemSize.Text = reader["itemsize"].ToString();
                    txtItemPrice.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcSunglass_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 7698);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemID.Text = reader["itemid"].ToString();
                    txtItemName.Text = reader["itemname"].ToString();
                    txtItemSize.Text = reader["itemsize"].ToString();
                    txtItemPrice.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcDress_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 7388);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDF.Text = reader["itemid"].ToString();
                    txtItemNameF.Text = reader["itemname"].ToString();
                    txtItemSizeF.Text = reader["itemsize"].ToString();
                    txtItemPriceF.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 7399);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDF.Text = reader["itemid"].ToString();
                    txtItemNameF.Text = reader["itemname"].ToString();
                    txtItemSizeF.Text = reader["itemsize"].ToString();
                    txtItemPriceF.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcSweater_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 8732);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDF.Text = reader["itemid"].ToString();
                    txtItemNameF.Text = reader["itemname"].ToString();
                    txtItemSizeF.Text = reader["itemsize"].ToString();
                    txtItemPriceF.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcDress2_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 8712);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDF.Text = reader["itemid"].ToString();
                    txtItemNameF.Text = reader["itemname"].ToString();
                    txtItemSizeF.Text = reader["itemsize"].ToString();
                    txtItemPriceF.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 8231);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDF.Text = reader["itemid"].ToString();
                    txtItemNameF.Text = reader["itemname"].ToString();
                    txtItemSizeF.Text = reader["itemsize"].ToString();
                    txtItemPriceF.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcTops_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 8821);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDF.Text = reader["itemid"].ToString();
                    txtItemNameF.Text = reader["itemname"].ToString();
                    txtItemSizeF.Text = reader["itemsize"].ToString();
                    txtItemPriceF.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnAddToCartF_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtItemQuantityF.Text, out int qty) && decimal.TryParse(txtItemPriceF.Text, out decimal price))
            {
                decimal total = qty * price;

                dgvCart.Rows.Add(
                    txtItemIDF.Text,
                    txtItemNameF.Text,
                    txtItemSizeF.Text,
                    price.ToString("0.00"),
                    qty,
                    total.ToString("0.00")
                );

                MessageBox.Show("Item added to cart!");
                ClearAll();
            }
            else
            {
                MessageBox.Show("Please enter a valid quantity.");
            }
        }

        private void txtItemQuantityF_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtItemPriceF.Text, out decimal price) &&
                   int.TryParse(txtItemQuantityF.Text, out int qty))
            {
                txtTotalF.Text = (price * qty).ToString("0.00");
            }
            else
            {
                txtTotalF.Text = "0.00";
            }
        }

        private void pcJacket_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 8830);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDM.Text = reader["itemid"].ToString();
                    txtItemNameM.Text = reader["itemname"].ToString();
                    txtItemSizeM.Text = reader["itemsize"].ToString();
                    txtItemPriceM.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcPolo_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 1830);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDM.Text = reader["itemid"].ToString();
                    txtItemNameM.Text = reader["itemname"].ToString();
                    txtItemSizeM.Text = reader["itemsize"].ToString();
                    txtItemPriceM.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcPoloJacket_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 2384);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDM.Text = reader["itemid"].ToString();
                    txtItemNameM.Text = reader["itemname"].ToString();
                    txtItemSizeM.Text = reader["itemsize"].ToString();
                    txtItemPriceM.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcPolo2_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 2534);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDM.Text = reader["itemid"].ToString();
                    txtItemNameM.Text = reader["itemname"].ToString();
                    txtItemSizeM.Text = reader["itemsize"].ToString();
                    txtItemPriceM.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void pcPoloSweater2_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 2867);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDM.Text = reader["itemid"].ToString();
                    txtItemNameM.Text = reader["itemname"].ToString();
                    txtItemSizeM.Text = reader["itemsize"].ToString();
                    txtItemPriceM.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnAddToCartM_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtItemQuantityM.Text, out int qty) && decimal.TryParse(txtItemPriceM.Text, out decimal price))
            {
                decimal total = qty * price;

                dgvCart.Rows.Add(
                    txtItemIDM.Text,
                    txtItemNameM.Text,
                    txtItemSizeM.Text,
                    price.ToString("0.00"),
                    qty,
                    total.ToString("0.00")
                );

                MessageBox.Show("Item added to cart!");
                ClearAll();
            }
            else
            {
                MessageBox.Show("Please enter a valid quantity.");
            }
        }

        private void txtItemQuantityM_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtItemPriceM.Text, out decimal price) &&
                   int.TryParse(txtItemQuantityM.Text, out int qty))
            {
                txtTotalM.Text = (price * qty).ToString("0.00");
            }
            else
            {
                txtTotalM.Text = "0.00";
            }
        }
        private void ClearAll()
        {
            txtItemID.Clear();
            txtItemName.Clear();
            txtItemSize.Clear();
            txtItemPrice.Clear();
            txtItemQuantity.Clear();
            txtTotal.Clear();

            txtItemIDF.Clear();
            txtItemNameF.Clear();
            txtItemSizeF.Clear();
            txtItemPriceF.Clear();
            txtItemQuantityF.Clear();
            txtTotalF.Clear();

            txtItemIDM.Clear();
            txtItemNameM.Clear();
            txtItemSizeM.Clear();
            txtItemPriceM.Clear();
            txtItemQuantityM.Clear();
            txtTotalM.Clear();
        }

        private void pcPolo3_Click(object sender, EventArgs e)
        {
            SetConnection();
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM items WHERE itemid = @id", conn);
                cmd.Parameters.AddWithValue("@id", 3467);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtItemIDM.Text = reader["itemid"].ToString();
                    txtItemNameM.Text = reader["itemname"].ToString();
                    txtItemSizeM.Text = reader["itemsize"].ToString();
                    txtItemPriceM.Text = reader["itemprice"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + "Failed");
            }
            finally
            {
                conn.Close();
            }
        }
    }
    }
    
    
    
    
    

