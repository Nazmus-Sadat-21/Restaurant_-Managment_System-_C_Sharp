using System;
using System.Collections;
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
    public partial class DashBoard2 : UserControl
    {
        public DashBoard2()
        {
            InitializeComponent();
        }

        private void DashBoard2Panel_Paint(object sender, PaintEventArgs e)
        {
            CountData($"select Count(*) from UserInfo");
            User.Text = count.ToString();

            CountData($"select Count(*) from Inventory");
            Product.Text = count.ToString();

            LoadData();

            TotalRevenue();

        }


        int count=0;
        private void CountData(string query)
        {
            try
            {
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;
                //cmd.ExecuteNonQuery();
                count = (int)cmd.ExecuteScalar();

                con.Close();


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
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
                cmd.CommandText = $"Select * from TotalSale where Date = '{DateTime.Now.ToString("dd-MM-yyyy")}'";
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


        private void TotalRevenue()
        {
            try
            {
                int total = 0;
                int todaySale = 0;
                string conPath = DataAccess.ConString;
                var con = new SqlConnection();
                con.ConnectionString = conPath;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"select * from TotalSale ; select * from TotalSale where Date = '{DateTime.Now.ToString("dd-MM-yyyy")}'  ";
                cmd.ExecuteNonQuery();

                
                DataSet dt = new DataSet();
                SqlDataAdapter data = new SqlDataAdapter(cmd);
                data.Fill(dt);

                foreach (DataRow row in dt.Tables[0].Rows)
                {
                    
                     total += Convert.ToInt32(row["Total"].ToString());

                  


                }
                foreach (DataRow row in dt.Tables[1].Rows)
                {

                    todaySale += Convert.ToInt32(row["Total"].ToString());




                }

                con.Close();
                Revenue.Text = total.ToString() + "TK";
                TodaySale.Text = todaySale.ToString() + "TK";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



    }
}
