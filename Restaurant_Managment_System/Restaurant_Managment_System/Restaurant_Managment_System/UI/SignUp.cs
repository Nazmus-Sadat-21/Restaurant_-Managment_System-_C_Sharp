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
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            if (User.Text == "" || pass.Text == ""|| rePassword.Text == ""||Phone.Text == "")
            {
                MessageBox.Show("Fill Your all Information");
                return;
            }
            if (rePassword.Text!=pass.Text)
            {
                MessageBox.Show("Check your password again");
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
                cmd.CommandText = $"insert into UserInfo values ('{User.Text}','{pass.Text}','{Phone.Text}')";
                cmd.ExecuteNonQuery();

                

                con.Close();
                MessageBox.Show($"SignUp Successful", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Login l = new Login();
                l.Show();
                this.Hide();



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }
        }

        private void SignUp_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login l = new Login();
            l.Show();
            this.Hide();
        }
    }
}
