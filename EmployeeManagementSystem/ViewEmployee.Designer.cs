namespace EmployeeManagementSystem
{
    partial class ViewEmployee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewEmployee));
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label10 = new Label();
            pictureBox7 = new PictureBox();
            label11 = new Label();
            label2 = new Label();
            txtEmpId = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnRefresh = new Button();
            btnHome = new Button();
            label12 = new Label();
            panel1 = new Panel();
            btnPrint = new Button();
            lblEmpEducation = new Label();
            lblEmpBirthDate = new Label();
            lblEmpGender = new Label();
            lblEmpName = new Label();
            lblEmpId = new Label();
            lblEmpPhone = new Label();
            lblEmpPosition = new Label();
            lblEmpAddress = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.OrangeRed;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(12, 9);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 86);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(97, 50);
            label1.Name = "label1";
            label1.Size = new Size(190, 31);
            label1.TabIndex = 5;
            label1.Text = "Employee Details";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(993, 9);
            label10.Name = "label10";
            label10.Size = new Size(28, 31);
            label10.TabIndex = 6;
            label10.Text = "X";
            label10.Click += label10_Click;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.White;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(861, 617);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(40, 25);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 13;
            pictureBox7.TabStop = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Location = new Point(907, 617);
            label11.Name = "label11";
            label11.Size = new Size(114, 25);
            label11.TabIndex = 14;
            label11.Text = "Prajakta2026";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.OrangeRed;
            label2.Location = new Point(272, 67);
            label2.Name = "label2";
            label2.Size = new Size(120, 28);
            label2.TabIndex = 0;
            label2.Text = "Employee Id";
            // 
            // txtEmpId
            // 
            txtEmpId.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtEmpId.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtEmpId.Location = new Point(417, 71);
            txtEmpId.Name = "txtEmpId";
            txtEmpId.Size = new Size(158, 27);
            txtEmpId.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OrangeRed;
            label3.Location = new Point(537, 156);
            label3.Name = "label3";
            label3.Size = new Size(155, 28);
            label3.TabIndex = 2;
            label3.Text = "Employee Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.OrangeRed;
            label4.Location = new Point(115, 203);
            label4.Name = "label4";
            label4.Size = new Size(173, 28);
            label4.TabIndex = 4;
            label4.Text = "Employee Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.OrangeRed;
            label5.Location = new Point(115, 247);
            label5.Name = "label5";
            label5.Size = new Size(173, 28);
            label5.TabIndex = 5;
            label5.Text = "Employee Position";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.OrangeRed;
            label6.Location = new Point(537, 203);
            label6.Name = "label6";
            label6.Size = new Size(167, 28);
            label6.TabIndex = 8;
            label6.Text = "Employee Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.OrangeRed;
            label7.Location = new Point(118, 290);
            label7.Name = "label7";
            label7.Size = new Size(158, 28);
            label7.TabIndex = 10;
            label7.Text = "Employee Phone";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.OrangeRed;
            label8.Location = new Point(537, 247);
            label8.Name = "label8";
            label8.Size = new Size(190, 28);
            label8.TabIndex = 12;
            label8.Text = "Employee Birth Date";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.OrangeRed;
            label9.Location = new Point(537, 296);
            label9.Name = "label9";
            label9.Size = new Size(173, 22);
            label9.TabIndex = 14;
            label9.Text = "Employee Education";
            label9.Click += label9_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.OrangeRed;
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(596, 67);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(108, 39);
            btnRefresh.TabIndex = 16;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += button1_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.OrangeRed;
            btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(537, 413);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(108, 46);
            btnHome.TabIndex = 19;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += button4_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.OrangeRed;
            label12.Location = new Point(118, 156);
            label12.Name = "label12";
            label12.Size = new Size(120, 28);
            label12.TabIndex = 21;
            label12.Text = "Employee Id";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnPrint);
            panel1.Controls.Add(lblEmpEducation);
            panel1.Controls.Add(lblEmpBirthDate);
            panel1.Controls.Add(lblEmpGender);
            panel1.Controls.Add(lblEmpName);
            panel1.Controls.Add(lblEmpId);
            panel1.Controls.Add(lblEmpPhone);
            panel1.Controls.Add(lblEmpPosition);
            panel1.Controls.Add(lblEmpAddress);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(btnHome);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtEmpId);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(1, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(1030, 510);
            panel1.TabIndex = 7;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.OrangeRed;
            btnPrint.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(373, 413);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(108, 46);
            btnPrint.TabIndex = 30;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += button2_Click;
            // 
            // lblEmpEducation
            // 
            lblEmpEducation.AutoSize = true;
            lblEmpEducation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpEducation.ForeColor = Color.Navy;
            lblEmpEducation.Location = new Point(759, 290);
            lblEmpEducation.Name = "lblEmpEducation";
            lblEmpEducation.Size = new Size(190, 28);
            lblEmpEducation.TabIndex = 29;
            lblEmpEducation.Text = "Employee Education";
            // 
            // lblEmpBirthDate
            // 
            lblEmpBirthDate.AutoSize = true;
            lblEmpBirthDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpBirthDate.ForeColor = Color.Navy;
            lblEmpBirthDate.Location = new Point(759, 247);
            lblEmpBirthDate.Name = "lblEmpBirthDate";
            lblEmpBirthDate.Size = new Size(190, 28);
            lblEmpBirthDate.TabIndex = 28;
            lblEmpBirthDate.Text = "Employee Birth Date";
            // 
            // lblEmpGender
            // 
            lblEmpGender.AutoSize = true;
            lblEmpGender.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpGender.ForeColor = Color.Navy;
            lblEmpGender.Location = new Point(759, 203);
            lblEmpGender.Name = "lblEmpGender";
            lblEmpGender.Size = new Size(167, 28);
            lblEmpGender.TabIndex = 27;
            lblEmpGender.Text = "Employee Gender";
            // 
            // lblEmpName
            // 
            lblEmpName.AutoSize = true;
            lblEmpName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpName.ForeColor = Color.Navy;
            lblEmpName.Location = new Point(759, 156);
            lblEmpName.Name = "lblEmpName";
            lblEmpName.Size = new Size(155, 28);
            lblEmpName.TabIndex = 26;
            lblEmpName.Text = "Employee Name";
            // 
            // lblEmpId
            // 
            lblEmpId.AutoSize = true;
            lblEmpId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpId.ForeColor = Color.Navy;
            lblEmpId.Location = new Point(333, 156);
            lblEmpId.Name = "lblEmpId";
            lblEmpId.Size = new Size(120, 28);
            lblEmpId.TabIndex = 25;
            lblEmpId.Text = "Employee Id";
            // 
            // lblEmpPhone
            // 
            lblEmpPhone.AutoSize = true;
            lblEmpPhone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpPhone.ForeColor = Color.Navy;
            lblEmpPhone.Location = new Point(333, 290);
            lblEmpPhone.Name = "lblEmpPhone";
            lblEmpPhone.Size = new Size(158, 28);
            lblEmpPhone.TabIndex = 24;
            lblEmpPhone.Text = "Employee Phone";
            // 
            // lblEmpPosition
            // 
            lblEmpPosition.AutoSize = true;
            lblEmpPosition.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpPosition.ForeColor = Color.Navy;
            lblEmpPosition.Location = new Point(333, 247);
            lblEmpPosition.Name = "lblEmpPosition";
            lblEmpPosition.Size = new Size(173, 28);
            lblEmpPosition.TabIndex = 23;
            lblEmpPosition.Text = "Employee Position";
            // 
            // lblEmpAddress
            // 
            lblEmpAddress.AutoSize = true;
            lblEmpAddress.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpAddress.ForeColor = Color.Navy;
            lblEmpAddress.Location = new Point(333, 203);
            lblEmpAddress.Name = "lblEmpAddress";
            lblEmpAddress.Size = new Size(173, 28);
            lblEmpAddress.TabIndex = 22;
            lblEmpAddress.Text = "Employee Address";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            // 
            // ViewEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OrangeRed;
            ClientSize = new Size(1033, 644);
            Controls.Add(label11);
            Controls.Add(pictureBox7);
            Controls.Add(panel1);
            Controls.Add(label10);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ViewEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViewEmployee";
            Load += ViewEmployee_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox2;
        private Label label1;
        private Label label10;
        private PictureBox pictureBox7;
        private Label label11;
        private Label label2;
        private TextBox txtEmpId;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button btnRefresh;
        private Button btnHome;
        private Label label12;
        private Panel panel1;
        private Label lblEmpId;
        private Label lblEmpPhone;
        private Label lblEmpPosition;
        private Label lblEmpAddress;
        private Label lblEmpEducation;
        private Label lblEmpBirthDate;
        private Label lblEmpGender;
        private Label lblEmpName;
        private Button btnPrint;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}