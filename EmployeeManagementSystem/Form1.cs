using System;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Form1 : Form
    {
        int startpoint = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            startpoint += 1;
            ProgressCircle.Value = startpoint;

            if (ProgressCircle.Value >= 100)
            {
                timer1.Stop();

                Login log = new Login();
                log.Show();
                this.Hide();
            }
        }
    }
}