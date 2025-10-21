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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Restaurant_Managment_System.UI
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            if (User.Text == ""||pass.Text == "")
            {
                MessageBox.Show("Fill Your all Information");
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
                cmd.CommandText = $"Select * from UserInfo where UserName = '{User.Text}' and Password = '{pass.Text}'";
                cmd.ExecuteNonQuery();

                DataTable dt = new DataTable();
                SqlDataAdapter data = new SqlDataAdapter(cmd);
                data.Fill(dt);

                if (dt.Rows.Count != 1)
                {
                    MessageBox.Show($"Invalid User Name or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;

                }
                else
                {

                    MessageBox.Show($"Login Successful , Welcome {User.Text}", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataAccess.UserName = dt.Rows[0]["UserName"].ToString();    
                    DashBoard  d= new DashBoard();
                    d.Show();
                    this.Hide();
                }


                con.Close();




            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }

        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            SignUp s  = new SignUp();
            s.Show();
            this.Hide();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2CheckBox1.Checked == true)
            {
                pass.UseSystemPasswordChar = false;
            }
            else
            {
                pass.UseSystemPasswordChar = true;
            }
        }

    }
}
