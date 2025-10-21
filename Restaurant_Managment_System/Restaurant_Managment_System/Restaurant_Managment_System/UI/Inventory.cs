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
using System.Xml.Linq;
using System.Drawing;
using System.IO;

namespace Restaurant_Managment_System.UI
{
    public partial class Inventory : UserControl
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog d = new OpenFileDialog();
                d.Filter = "Image Files (*.jpg *.png|*.jpg;*.png)";
                string imagePath = "";

                if (d.ShowDialog() == DialogResult.OK)
                {
                    imagePath = d.FileName;
                    guna2PictureBox1.ImageLocation = imagePath;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }


        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            dataRefresh();
            LoadData();
        }

        private void dataRefresh()
        {
            ID.Text = "Auto Generated";
            Catagory.SelectedIndex = -1;
            Name.Text = "";
            Stock.Text = "";
            Status.SelectedIndex = -1 ;
            Price.Text = "";
            guna2PictureBox1.Image = null;

        }

        private void LoadData()
        {
           
            if (dataGridView1.Columns.Contains("Image"))
                dataGridView1.Columns["Image"].Visible = false;


            try
            {


                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"select Inventory.ID , Catagories.Catagory ,Inventory.Name ,Inventory.Stock ,Inventory.Status  ,Inventory.Price  ,Inventory.Image  ,Inventory.Date     from Inventory inner join Catagories on Catagories.ID  = Inventory.CatagoryID ; select * from Catagories where Status = 'Active'";
                cmd.ExecuteNonQuery();

                DataSet ds = new DataSet();
                SqlDataAdapter data = new SqlDataAdapter(cmd);
                data.Fill(ds);

                con.Close();

                //dataGridView1.AutoGenerateColumns = false;
                //dataGridView1.DataSource = dt.Tables[0];
                //dataGridView1.Refresh();
                //dataGridView1.ClearSelection();

                //Catagory.DataSource = ds.Tables[1];
                //Catagory.DisplayMember = "Catagory";
                //Catagory.ValueMember = "ID";



                DataTable dtInventory = ds.Tables[0];
                DataTable dtCategories = ds.Tables[1];

                // Add ImageDisplay column for actual images
                if (!dtInventory.Columns.Cast<DataColumn>()
                       .Any(c => c.ColumnName.Trim().Equals("ImageDisplay", StringComparison.OrdinalIgnoreCase)))
                {
                    dtInventory.Columns.Add("ImageDisplay", typeof(System.Drawing.Image));
                }

                // Load images safely
                foreach (DataRow row in dtInventory.Rows)
                {
                    try
                    {
                        string imgPath = row["Image"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                        {
                            using (var tempImg = System.Drawing.Image.FromFile(imgPath))
                            {
                                row["ImageDisplay"] = new Bitmap(tempImg); // copy to avoid file lock
                            }
                        }
                        else
                        {
                            row["ImageDisplay"] = null;
                        }
                    }
                    catch
                    {
                        row["ImageDisplay"] = null;
                    }
                }

                // Bind inventory to DataGridView
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dtInventory;
                DataGridViewImageColumn imgCol = (DataGridViewImageColumn)dataGridView1.Columns["Column9"];
                imgCol.DataPropertyName = "ImageDisplay"; // bind to Image objects
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;


                dataGridView1.Refresh();
                dataGridView1.ClearSelection();

                // Bind categories to ComboBox
                Catagory.DataSource = dtCategories;
                Catagory.DisplayMember = "Catagory";
                Catagory.ValueMember = "ID";
            


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
            dataRefresh();
            LoadData();
          
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (Catagory.SelectedIndex == -1 || Name.Text == "" || Stock.Text == "" || Status.SelectedIndex == -1 || Price.Text == "" || guna2PictureBox1.ImageLocation == null)
            {
                MessageBox.Show("Please fill all the information before saving!");
                return;
            }
            if (ID.Text != "Auto Generated")
            {
                MessageBox.Show("You can't entry selected data");
                return;
            }
            try
            {

                DateTime  d = DateTime.Now;

                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"insert into Inventory values ('{Catagory.SelectedValue}', '{Name.Text}', '{Stock.Text}', '{Status.Text}', '{Price.Text}', '{guna2PictureBox1.ImageLocation}', '{d.ToString("dd-MM-yyyy")}')";
                cmd.ExecuteNonQuery();





                con.Close();

                MessageBox.Show("New Entry Successful");
                LoadData();
                dataRefresh();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show($"Please select a data first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult d = MessageBox.Show($"Are You Sure to delete", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.No)
            {
                LoadData();
                dataRefresh();
                return;
            }
            try
            {


                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"Delete from Inventory where ID = '{ID.Text}'";
                cmd.ExecuteNonQuery();





                con.Close();

                MessageBox.Show("Delete Successful");
                LoadData();
                dataRefresh();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }


            try
            {
                
                ID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString(); 
                Catagory.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString(); 
                Name.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString(); 
                Stock.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString(); 
                Status.SelectedItem = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString(); 
                Price.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString(); 

                // Load image safely
                string imgPath = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString(); 
                if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                {
                    guna2PictureBox1.Image = new Bitmap(imgPath);
                    guna2PictureBox1.ImageLocation = imgPath;
                }
                else
                {
                    guna2PictureBox1.Image = null;
                    guna2PictureBox1.ImageLocation = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show($"Please select a data first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult d = MessageBox.Show($"Are You Sure to Update", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.No)
            {
                LoadData();
                dataRefresh();
                return;
            }
            try
            {


                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"UPDATE Inventory SET " +
                           $"CatagoryID = '{Catagory.SelectedValue}', " +
                           $"Name = '{Name.Text}', " +
                           $"Stock = '{Stock.Text}', " +
                           $"Status = '{Status.Text}', " +
                           $"Price = '{Price.Text}', " +
                           $"Image = '{guna2PictureBox1.ImageLocation}' " +
                           $"WHERE ID = '{ID.Text}'";
                cmd.ExecuteNonQuery();





                con.Close();

                MessageBox.Show("Update Successful");
                LoadData();
                dataRefresh();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }



    }
}
