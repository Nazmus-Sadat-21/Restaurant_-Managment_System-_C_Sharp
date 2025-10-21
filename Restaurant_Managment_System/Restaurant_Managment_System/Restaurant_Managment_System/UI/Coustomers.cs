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
    public partial class Coustomers : UserControl
    {
        public Coustomers()
        {
            InitializeComponent();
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
                cmd.CommandText = $"Select * from TotalSale";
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
                int count = (int)cmd.ExecuteScalar();
                customer.Text = count.ToString();
                con.Close();


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }


        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
            LoadData();
            CountData();
        }
    }
}
