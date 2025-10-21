using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Restaurant_Managment_System.UI
{
    public partial class ProductCard : UserControl
    {
        public ProductCard()
        {
            InitializeComponent();
        }

        public int id { get; set; }
        public String Catagory { get; set; }

        public string name {
            get {  return Name.Text; } 
            set { Name.Text = value; }
        
        }
        public string price
        {
            get { return Price.Text; }
            set { Price.Text = value; }

        }
        public string stock
        {
            get { return Stock.Text; }
            set { Stock.Text = value; }

        }
        public System.Drawing.Image  productImage
        {
            get { return guna2PictureBox1.Image; }
            set { guna2PictureBox1.Image = value; }

        }

        
        private void Price_Click(object sender, EventArgs e)
        {

        }

        private void ProductCard_Load(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        int count = 0;
        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void label5_Click(object sender, EventArgs e)
        {
            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            count++;
            UpdateStock($"UPDATE Inventory SET Stock = Stock - 1 where ID = '{id}'");
            LoadCurrentStock();
            quantity.Text = count.ToString();
            //decimal priceValue = Convert.ToDecimal(Price.Text.Replace("Price : ", "").Replace(" TK", ""));
            //CartData.AddItem(id, Name.Text, priceValue);

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                quantity.Text = "0";
            }
            else
            {
                count--;
                UpdateStock($"UPDATE Inventory SET Stock = Stock + 1 where ID = '{id}'");
                LoadCurrentStock();
                quantity.Text = count.ToString();
            }
        }

        private void UpdateStock(string Q)
        {
            try
            {

                    
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = Q;

              
                cmd.ExecuteNonQuery();




                con.Close();

               
            
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }

        }

        private void LoadCurrentStock()
        {
            try
            {
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"SELECT Stock FROM Inventory WHERE ID = '{id}'";

                DataTable dt = new DataTable();
                SqlDataAdapter data = new SqlDataAdapter(cmd);
                data.Fill(dt);

                if (dt.Rows.Count == 1)
                {
                    Stock.Text = $"Stock : {dt.Rows[0]["Stock"].ToString()}";
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public event EventHandler ItemAdded;
        private void Add_Click(object sender, EventArgs e)
        {
            
            decimal priceValue = Convert.ToDecimal(Price.Text.Replace("Price : ", "").Replace(" TK", ""));
            int qty = int.Parse(quantity.Text); // use your quantity label value
            CartData.AddItem(id, Name.Text, priceValue, qty);
            //CartData.GetGrandTotal();
            ItemAdded?.Invoke(this, EventArgs.Empty);

            count = 0;
            quantity.Text = count.ToString();

        }



    }
}
