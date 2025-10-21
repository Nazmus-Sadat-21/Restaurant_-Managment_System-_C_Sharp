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

namespace Restaurant_Managment_System.UI
{
    public partial class Catagories : UserControl
    {
        public Catagories()
        {
            InitializeComponent();
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {
            LoadData();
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
                cmd.CommandText = $"Select * from Catagories";
                cmd.ExecuteNonQuery();

                DataTable dt = new DataTable();
                SqlDataAdapter data = new SqlDataAdapter(cmd);
                data.Fill(dt);

                con.Close();

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
                dataGridView1.ClearSelection();




            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }

        private void Catagories_Load(object sender, EventArgs e)
        {
              //LoadData();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (CaName.Text == ""||Status.Text == "")
            {
                MessageBox.Show("Fill Your all Information");
                return;
            }
            if (ID.Text != "Auto Generated")
            {
                MessageBox.Show("You can't entry selected data");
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
                cmd.CommandText = $"Insert into Catagories Values('{CaName.Text}','{Status.Text}')";
                cmd.ExecuteNonQuery();

               
               


                con.Close();

                MessageBox.Show("New Entry Successful");
                LoadData();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }







        }


        private void guna2Button6_Click(object sender, EventArgs e)
        {
            LoadData();
            CaName.Text = "";
            Status.SelectedIndex = -1;
            ID.Text = "Auto Generated";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <0)
            {
                return;
            }

            ID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            CaName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            Status.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();



        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show($"Please select a data first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult d  =MessageBox.Show($"Are You Sure to delete", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.No)
            {
                LoadData() ;
                CaName.Text = "";
                Status.SelectedItem = -1;
                ID.Text = "Auto Generated";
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
                cmd.CommandText = $"Delete from Catagories where ID = '{ID.Text}'";
                cmd.ExecuteNonQuery();





                con.Close();

                MessageBox.Show("Delete Successful");
                LoadData();
                CaName.Text = "";
                Status.SelectedIndex = -1;
                ID.Text = "Auto Generated";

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
                CaName.Text = "";
                Status.SelectedIndex = -1;
                ID.Text = "Auto Generated";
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
                cmd.CommandText = $"Update Catagories set Catagory = '{CaName.Text}' , Status = '{Status.Text}' where ID = '{ID.Text}'";
                cmd.ExecuteNonQuery();





                con.Close();

                MessageBox.Show("Upadte Successful");
                LoadData();
                CaName.Text = "";
                Status.SelectedIndex = -1;
                ID.Text = "Auto Generated";

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }
    }
}
