using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurant_Managment_System.UI
{
    public partial class Shop : UserControl
    {
        public static string Total = "";
        public Shop()
        {
            InitializeComponent();
            //LoadData();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
            LoadData();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = CartData.CartTable;
            dataGridView1.Refresh();
            dataGridView1.ClearSelection();

            Total = TotalAmount.Text;
            
        }

        public void CardItem(int id ,string name , string price ,string stock, System.Drawing.Image image )
        {
            var card = new ProductCard()
            {
                id = id,
                name = name,
                price = $"Price : {price} TK",
                stock = $"Stock : {stock}",
                productImage = image,
                
            };

            card.ItemAdded += (s, e) => UpdateTotalBox();

            flowLayoutPanel1.Controls.Add(card);
          
        }


        private void LoadData()
        {
            try
            {
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "SELECT *  FROM Inventory WHERE status = 'Active'";
                cmd.ExecuteNonQuery();

                SqlDataAdapter data = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                data.Fill(dt);

                flowLayoutPanel1.Controls.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["id"]);
                    string name = row["Name"].ToString();
                    string price = row["Price"].ToString();
                    string stock = row["Stock"].ToString();
                    

                    System.Drawing.Image img = null;
                    if (row["image"] != DBNull.Value)
                    {
                        string imagePath = row["image"].ToString();
                        if (File.Exists(imagePath))
                        {
                            img = System.Drawing.Image.FromFile(imagePath);
                        }
                    }


                    CardItem(id, name, price, stock, img);
                }

                con.Close();

                //dataGridView1.DataSource = CartData.CartTable;
                //dataGridView1.Refresh();
                //dataGridView1.ClearSelection();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            //LoadData();
        }

        private  void UpdateTotalBox()
        {
            TotalAmount.Text = CartData.GetGrandTotal().ToString("0.00");
        }

        bool trackOrder = false;
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (CartData.CartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Do you want to place the order?",
                "Confirm Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                CountData();
                InsertData();
               trackOrder= true;
                ConfirmOrder();
            }
            else
            {
                trackOrder = false;
                RestoreStock();
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearGridView();
            RestoreStock(); 
            trackOrder = false;
        }
        public void ClearGridView()
        {

            TotalAmount.Text = "";
            CartData.CartTable.Clear();
        }

        private void TotalAmount_TextChanged(object sender, EventArgs e)
        {
            
        }


        private void ConfirmOrder()
        {
            try
            {
                // Example: You can later save to Orders table here
                MessageBox.Show("Order Confirmed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RestoreStock()
        {
            try
            {
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                foreach (DataRow row in CartData.CartTable.Rows)
                {
                    int id = Convert.ToInt32(row["ID"]);
                    int qty = Convert.ToInt32(row["Quantity"]);

                    var cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandText = "UPDATE Inventory SET Stock = Stock + " + qty + " WHERE id = " + id + "";
                    cmd.ExecuteNonQuery();
                }

                con.Close();

                MessageBox.Show("Order canceled and stock restored.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearGridView();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (trackOrder == false)
            {
                MessageBox.Show(
                "Order is not confirmd yet?",
                "Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            }
            else
            {
                printPreviewDialog1.Document = printDocument1;
                printPreviewDialog1.PrintPreviewControl.Zoom = 1.0; // full size
                printPreviewDialog1.ShowDialog();
            }
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                // Load your logo
                System.Drawing.Image logo = System.Drawing.Image.FromFile(@"D:\Restaurant_Managment_System\Restaurant_Managment_System\Image\6978167.png");

                // Define fonts
                Font headerFont = new Font("Segoe UI", 18, FontStyle.Bold);
                Font subHeaderFont = new Font("Segoe UI", 10, FontStyle.Italic);
                Font bodyFont = new Font("Consolas", 10, FontStyle.Regular);
                Font totalFont = new Font("Segoe UI", 12, FontStyle.Bold);
                Font thankFont = new Font("Segoe Script", 11, FontStyle.Italic);

                float y = 40;
                float leftMargin = 60;
                float centerX = e.PageBounds.Width / 2;

                // ---- HEADER LOGO ----
                e.Graphics.DrawImage(logo, centerX - 40, y, 80, 80);
                y += 90;

                // ---- RESTAURANT NAME ----
                string title = " Yummy Chicken ";
                SizeF titleSize = e.Graphics.MeasureString(title, headerFont);
                e.Graphics.DrawString(title, headerFont, Brushes.DarkRed, centerX - titleSize.Width / 2, y);
                y += 35;

                // ---- SUBTITLE ----
                string subtitle = "Fresh • Crispy • Delicious";
                SizeF subSize = e.Graphics.MeasureString(subtitle, subHeaderFont);
                e.Graphics.DrawString(subtitle, subHeaderFont, Brushes.Gray, centerX - subSize.Width / 2, y);
                y += 25;

                // ---- LINE DECORATION ----
                e.Graphics.DrawLine(new Pen(Color.DarkRed, 2), leftMargin, y, e.PageBounds.Width - leftMargin, y);
                y += 15;

                // ---- RECEIPT HEADER ----
                e.Graphics.DrawString("Order Receipt", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, leftMargin, y);
                y += 25;
                e.Graphics.DrawString("Date: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"), bodyFont, Brushes.Black, leftMargin, y);
                y += 30;

                // ---- TABLE HEADER ----
                e.Graphics.FillRectangle(Brushes.MistyRose, leftMargin - 10, y - 5, 420, 20);
                e.Graphics.DrawString("Item", bodyFont, Brushes.Black, leftMargin, y);
                e.Graphics.DrawString("Qty", bodyFont, Brushes.Black, leftMargin + 200, y);
                e.Graphics.DrawString("Price", bodyFont, Brushes.Black, leftMargin + 270, y);
                e.Graphics.DrawString("Total", bodyFont, Brushes.Black, leftMargin + 350, y);
                y += 20;
                e.Graphics.DrawLine(Pens.Black, leftMargin - 10, y, leftMargin + 420, y);
                y += 10;

                // ---- ITEMS ----
                foreach (DataRow row in CartData.CartTable.Rows)
                {
                    string name = row["Name"].ToString();
                    int qty = Convert.ToInt32(row["Quantity"]);
                    decimal price = Convert.ToDecimal(row["Price"]);
                    decimal total = Convert.ToDecimal(row["Total"]);

                    e.Graphics.DrawString(name, bodyFont, Brushes.Black, leftMargin, y);
                    e.Graphics.DrawString(qty.ToString(), bodyFont, Brushes.Black, leftMargin + 200, y);
                    e.Graphics.DrawString(price.ToString("0.00"), bodyFont, Brushes.Black, leftMargin + 270, y);
                    e.Graphics.DrawString(total.ToString("0.00"), bodyFont, Brushes.Black, leftMargin + 350, y);

                    y += 22;
                }

                y += 10;
                e.Graphics.DrawLine(Pens.Black, leftMargin - 10, y, leftMargin + 420, y);
                y += 25;

                // ---- GRAND TOTAL BOX ----
                decimal grandTotal = CartData.GetGrandTotal();
                RectangleF totalBox = new RectangleF(leftMargin - 10, y, 420, 40);
                e.Graphics.FillRectangle(Brushes.LightGoldenrodYellow, totalBox);
                e.Graphics.DrawRectangle(Pens.DarkGoldenrod, Rectangle.Round(totalBox));
                e.Graphics.DrawString("Grand Total: " + grandTotal.ToString("0.00") + " TK", totalFont, Brushes.DarkGreen, leftMargin + 120, y + 10);
                y += 60;

                // ---- THANK YOU SECTION ----
                string thank = "Thank you for dining with us!";
                SizeF thankSize = e.Graphics.MeasureString(thank, thankFont);
                e.Graphics.DrawString(thank, thankFont, Brushes.DarkRed, centerX - thankSize.Width / 2, y);
                y += 25;

                string visit = "Visit Again";
                SizeF visitSize = e.Graphics.MeasureString(visit, subHeaderFont);
                e.Graphics.DrawString(visit, subHeaderFont, Brushes.Gray, centerX - visitSize.Width / 2, y);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        int DataCount = 0;
        private void CountData()
        {
            try
            {
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"select count(*) from TotalSale";
                //cmd.ExecuteNonQuery();
                DataCount = (int)cmd.ExecuteScalar();

                con.Close();


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }

       

        private void InsertData()
        {
            try
            {
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                // Combine all items into comma-separated values
                string names = string.Join(",", CartData.CartTable.AsEnumerable().Select(r => r["Name"].ToString()));
                string prices = string.Join(",", CartData.CartTable.AsEnumerable().Select(r => r["Price"].ToString()));
                string qtys = string.Join(",", CartData.CartTable.AsEnumerable().Select(r => r["Quantity"].ToString()));
                string total = string.Join(",", CartData.CartTable.AsEnumerable().Select(r => r["Total"].ToString()));
                decimal grandTotal = CartData.CartTable.AsEnumerable().Sum(r => Convert.ToDecimal(r["Total"]));


                // Customer ID example: CustID_1, CustID_2, etc.
                string custId = $"CustID_{DataCount + 1}";

                // Insert one row with combined data
                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"INSERT INTO TotalSale VALUES ( '{custId}', '{names}', '{prices}', '{qtys}', '{grandTotal}','{DateTime.Now.ToString("dd-MM-yyyy")}')";
                cmd.ExecuteNonQuery();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
