namespace EmployeeManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            label2 = new Label();
            ProgressCircle = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            MyProgress = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            ProgressCircle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MyProgress).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.OrangeRed;
            label1.Location = new Point(122, 22);
            label1.Name = "label1";
            label1.Size = new Size(461, 33);
            label1.TabIndex = 0;
            label1.Text = "EMPOLYEE MANGEMENT SYSTEM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.OrangeRed;
            label2.Location = new Point(414, 262);
            label2.Name = "label2";
            label2.Size = new Size(148, 19);
            label2.TabIndex = 1;
            label2.Text = "DevlopedByPrajakta";
            // 
            // ProgressCircle
            // 
            ProgressCircle.Controls.Add(MyProgress);
            ProgressCircle.FillColor = Color.FromArgb(200, 213, 218, 223);
            ProgressCircle.FillThickness = 10;
            ProgressCircle.Font = new Font("Segoe UI", 12F);
            ProgressCircle.ForeColor = Color.White;
            ProgressCircle.Location = new Point(251, 67);
            ProgressCircle.Minimum = 0;
            ProgressCircle.Name = "ProgressCircle";
            ProgressCircle.ProgressColor = Color.OrangeRed;
            ProgressCircle.ProgressColor2 = Color.OrangeRed;
            ProgressCircle.ProgressThickness = 10;
            ProgressCircle.ShadowDecoration.CustomizableEdges = customizableEdges2;
            ProgressCircle.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            ProgressCircle.Size = new Size(153, 153);
            ProgressCircle.TabIndex = 2;
            // 
            // MyProgress
            // 
            MyProgress.Image = (Image)resources.GetObject("MyProgress.Image");
            MyProgress.ImageRotate = 0F;
            MyProgress.InitialImage = null;
            MyProgress.Location = new Point(30, 26);
            MyProgress.Name = "MyProgress";
            MyProgress.ShadowDecoration.CustomizableEdges = customizableEdges1;
            MyProgress.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            MyProgress.Size = new Size(86, 92);
            MyProgress.SizeMode = PictureBoxSizeMode.Zoom;
            MyProgress.TabIndex = 0;
            MyProgress.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 50;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(656, 290);
            Controls.Add(ProgressCircle);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load_1;
            ProgressCircle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)MyProgress).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Guna.UI2.WinForms.Guna2CircleProgressBar ProgressCircle;
        private Guna.UI2.WinForms.Guna2CirclePictureBox MyProgress;
        private System.Windows.Forms.Timer timer1;
    }
}
