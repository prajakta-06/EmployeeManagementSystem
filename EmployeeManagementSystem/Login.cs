using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            txtUserId.KeyDown += txtUserId_KeyDown;
            txtPassword.KeyDown += txtPassword_KeyDown;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUserId.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter User Id and Password");
            }
            else if (txtUserId.Text == "Admin" && txtPassword.Text == "Admin123")
            {
                Home home = new Home();
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong User Id or Password");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserId.Clear();
            txtPassword.Clear();
            txtUserId.Focus();
        }

        private void Login_Load(object sender, EventArgs e)
        {

            this.CancelButton = btnClear;
        }
        private void txtUserId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
