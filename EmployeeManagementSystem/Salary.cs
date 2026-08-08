using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Printing;

namespace EmployeeManagementSystem
{
    public partial class Salary : Form
    {
        SqlConnection Con = new SqlConnection(
            @"Data Source=DESKTOP-AFFC36F;Initial Catalog=EmployeeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        int DailyBase;

        public Salary()
        {
            InitializeComponent();
        }

        private void Salary_Load(object sender, EventArgs e)
        {
            lblSalaryDetails.Text = "";
        }

        private void btnFetch_Click_1(object sender, EventArgs e)
        {
            if (txtEmpId.Text == "")
            {
                MessageBox.Show("Please Enter Employee Id");
                return;
            }

            try
            {
                Con.Open();

                string query = "SELECT EmpName, EmpPosition FROM Employees WHERE EmpId = @EmpId";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@EmpId", txtEmpId.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtEmpName.Text = dr["EmpName"].ToString();
                    txtPosition.Text = dr["EmpPosition"].ToString();
                    MessageBox.Show("Employee Data Fetched Successfully");
                }
                else
                {
                    MessageBox.Show("Employee Not Found");
                    txtEmpName.Clear();
                    txtPosition.Clear();
                }

                dr.Close();
                Con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (Con.State == ConnectionState.Open)
                    Con.Close();
            }
        }

        private void btnView_Click_1(object sender, EventArgs e)
        {
            if (txtEmpId.Text == "" || txtEmpName.Text == "" || txtPosition.Text == "" || txtWorkedDays.Text == "")
            {
                MessageBox.Show("Please Fill All Details");
                return;
            }

            if (Convert.ToInt32(txtWorkedDays.Text) > 28)
            {
                MessageBox.Show("Enter A Valid Number of Days");
                return;
            }

            if (txtPosition.Text == "Manager")
                DailyBase = 250;
            else if (txtPosition.Text == "Senior Developer")
                DailyBase = 200;
            else if (txtPosition.Text == "Junior Developer")
                DailyBase = 150;
            else
                DailyBase = 100;

            int WorkedDays = Convert.ToInt32(txtWorkedDays.Text);
            int TotalAmount = DailyBase * WorkedDays;

            lblSalaryDetails.Text =
                "Employee Id : " + txtEmpId.Text +
                "\nEmployee Name : " + txtEmpName.Text +
                "\nEmployee Position : " + txtPosition.Text +
                "\nDays Worked : " + WorkedDays +
                "\nDaily Salary Rs : " + DailyBase +
                "\nTotal Amount Rs : " + TotalAmount;
        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            if (lblSalaryDetails.Text == "")
            {
                MessageBox.Show("Please click View first");
                return;
            }
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(
                "SALARY SLIP",
                new Font("Segoe UI", 22, FontStyle.Bold),
                Brushes.OrangeRed,
                new Point(250, 50));

            e.Graphics.DrawString(
                lblSalaryDetails.Text,
                new Font("Segoe UI", 12, FontStyle.Regular),
                Brushes.Black,
                new Point(100, 120));
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label10_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnFetch.PerformClick(); // Fetch Data Button
                return true;
            }

            if (keyData == Keys.Escape)
            {
                btnHome.PerformClick(); // Home Button
                return true;
            }

            if (keyData == (Keys.Control | Keys.P))
            {
                btnPrint.PerformClick(); // Print Button
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}