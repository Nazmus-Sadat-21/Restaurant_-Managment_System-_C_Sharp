using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurant_Managment_System.UI
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void DashBoard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.Show();
            this.Hide();
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            heading.Text = $"Wlcome,{DataAccess.UserName}";
            dashBoard21.Visible = true;
            catagories2.Visible = false;
            coustomers1.Visible = false;
            inventory1.Visible = false;
            shop1.Visible = false;
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            catagories2.Visible = true;
            dashBoard21.Visible = false;
            coustomers1.Visible = false;
            inventory1.Visible = false;
            shop1.Visible = false;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            dashBoard21.Visible = true;
            catagories2.Visible = false;
            coustomers1.Visible = false;
            inventory1.Visible = false;
            shop1.Visible = false;
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            coustomers1.Visible = true;
            dashBoard21.Visible = false;
            catagories2.Visible = false;
            inventory1.Visible = false;
            shop1.Visible = false;
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            inventory1.Visible = true;
            coustomers1.Visible = false;
            dashBoard21.Visible = false;
            catagories2.Visible = false;
            shop1.Visible = false;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            shop1.Visible = true;
            inventory1.Visible = false;
            coustomers1.Visible = false;
            dashBoard21.Visible = false;
            catagories2.Visible = false;
        }
    }
}
