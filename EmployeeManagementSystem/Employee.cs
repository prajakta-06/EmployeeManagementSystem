using System;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
            this.KeyPreview = true;

        }

        SqlConnection Con = new SqlConnection(
            @"Data Source=DESKTOP-AFFC36F;Initial Catalog=EmployeeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        private void populate()
        {
            Con.Open();

            string query = "SELECT * FROM Employees";

            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            EmployeeDGV.DataSource = dt;

            EmployeeDGV.Columns["EmpId"].HeaderText = "Employee ID";
            EmployeeDGV.Columns["EmpName"].HeaderText = "Employee Name";
            EmployeeDGV.Columns["EmpAddress"].HeaderText = "Address";
            EmployeeDGV.Columns["EmpGender"].HeaderText = "Gender";
            EmployeeDGV.Columns["EmpPosition"].HeaderText = "Position";
            EmployeeDGV.Columns["EmpBirthDate"].HeaderText = "Birth Date";
            EmployeeDGV.Columns["EmpPhone"].HeaderText = "Phone";
            EmployeeDGV.Columns["EmpEducation"].HeaderText = "Education";

            EmployeeDGV.ColumnHeadersVisible = true;
            EmployeeDGV.ColumnHeadersHeight = 35;
            EmployeeDGV.EnableHeadersVisualStyles = false;

            EmployeeDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.OrangeRed;
            EmployeeDGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            EmployeeDGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.OrangeRed;
            EmployeeDGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            EmployeeDGV.ThemeStyle.HeaderStyle.BackColor = Color.OrangeRed;
            EmployeeDGV.ThemeStyle.HeaderStyle.ForeColor = Color.White;

            EmployeeDGV.DefaultCellStyle.BackColor = Color.White;
            EmployeeDGV.DefaultCellStyle.ForeColor = Color.Black;
            EmployeeDGV.DefaultCellStyle.SelectionBackColor = Color.OrangeRed;
            EmployeeDGV.DefaultCellStyle.SelectionForeColor = Color.White;

            EmployeeDGV.ThemeStyle.RowsStyle.SelectionBackColor = Color.OrangeRed;
            EmployeeDGV.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;

            EmployeeDGV.ThemeStyle.RowsStyle.SelectionBackColor = Color.White;
            EmployeeDGV.ThemeStyle.RowsStyle.SelectionForeColor = Color.Black;

            EmployeeDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            EmployeeDGV.AutoResizeColumns();
            EmployeeDGV.ReadOnly = true;
            EmployeeDGV.AllowUserToAddRows = false;
            EmployeeDGV.RowHeadersVisible = false;

            EmployeeDGV.ClearSelection();
            EmployeeDGV.CurrentCell = null;

            Con.Close();
        }
        private void Employee_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtEmpId.Text == "" ||
                txtEmpName.Text == "" ||
                txtEmpAddress.Text == "" ||
                txtPhone.Text == "" ||
                cmbGender.Text == "" ||
                cmbPosition.Text == "" ||
                cmbEducation.Text == "")
            {
                MessageBox.Show("Please fill all required employee details.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    Con.Open();

                    SqlCommand cmd = new SqlCommand(
                     "INSERT INTO Employees(EmpId, EmpName, EmpAddress, EmpGender, EmpPosition, EmpBirthDate, EmpPhone, EmpEducation) " +
                     "VALUES(@Id,@Name,@Address,@Gender,@Position,@BirthDate,@Phone,@Education)", Con);

                    cmd.Parameters.AddWithValue("@Id", txtEmpId.Text);
                    cmd.Parameters.AddWithValue("@Name", txtEmpName.Text);
                    cmd.Parameters.AddWithValue("@Address", txtEmpAddress.Text);
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@Position", cmbPosition.Text);
                    cmd.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value.Date);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Education", cmbEducation.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee added successfully.",
                    "Success",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information);

                    Con.Close();

                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtEmpId.Text == "")
            {
                MessageBox.Show("Select Employee To Edit");
            }
            else
            {
                try
                {
                    Con.Open();

                    SqlCommand cmd = new SqlCommand(
                    "UPDATE Employees SET EmpName=@Name, EmpAddress=@Address, EmpGender=@Gender, EmpPosition=@Position, EmpBirthDate=@BirthDate, EmpPhone=@Phone, EmpEducation=@Education WHERE EmpId=@Id",
                    Con);

                    cmd.Parameters.AddWithValue("@Id", txtEmpId.Text);
                    cmd.Parameters.AddWithValue("@Name", txtEmpName.Text);
                    cmd.Parameters.AddWithValue("@Address", txtEmpAddress.Text);
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@Position", cmbPosition.Text);
                    cmd.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value.Date);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Education", cmbEducation.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee updated successfully.",
                    "Updated",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information);

                    Con.Close();

                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }

        private void EmployeeDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtEmpId.Text = EmployeeDGV.SelectedRows[0].Cells[0].Value.ToString();
            txtEmpName.Text = EmployeeDGV.SelectedRows[0].Cells[1].Value.ToString();
            txtEmpAddress.Text = EmployeeDGV.SelectedRows[0].Cells[2].Value.ToString();
            cmbGender.Text = EmployeeDGV.SelectedRows[0].Cells[3].Value.ToString();
            cmbPosition.Text = EmployeeDGV.SelectedRows[0].Cells[4].Value.ToString();
            dtpBirthDate.Text = EmployeeDGV.SelectedRows[0].Cells[5].Value.ToString();
            txtPhone.Text = EmployeeDGV.SelectedRows[0].Cells[6].Value.ToString();
            cmbEducation.Text = EmployeeDGV.SelectedRows[0].Cells[7].Value.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtEmpId.Text == "")
            {
                MessageBox.Show("Employee deleted successfully.",
                "Deleted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    Con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Employees WHERE EmpId=@Id", Con);

                    cmd.Parameters.AddWithValue("@Id", txtEmpId.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Deleted Successfully");

                    Con.Close();
                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
                return true;
            }

            if (keyData == Keys.Escape)
            {
                button4.PerformClick(); // Home
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}