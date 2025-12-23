using EducationApplication.Presentation.UC;

namespace EducationApplication
{
    partial class FrmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            panel2 = new Panel();
            btnToggle = new Button();
            btnProfile = new Button();
            btnNotifile = new Button();
            btnExit = new Button();
            lbAdmin = new Label();
            pnContrlMain = new Panel();
      
            flpMenu = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnTeachers = new Button();
            btnStudents = new Button();
            btnClasses = new Button();
            btnPayments = new Button();
            btnDayTime = new Button();
            btnReport = new Button();
            btnSetting = new Button();
            panel2.SuspendLayout();
            pnContrlMain.SuspendLayout();
            flpMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.DodgerBlue;
            panel2.Controls.Add(btnToggle);
            panel2.Controls.Add(btnProfile);
            panel2.Controls.Add(btnNotifile);
            panel2.Controls.Add(btnExit);
            panel2.Controls.Add(lbAdmin);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1193, 46);
            panel2.TabIndex = 1;
            // 
            // btnToggle
            // 
            btnToggle.BackgroundImage = (Image)resources.GetObject("btnToggle.BackgroundImage");
            btnToggle.BackgroundImageLayout = ImageLayout.Stretch;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI", 10F);
            btnToggle.ForeColor = Color.White;
            btnToggle.Location = new Point(163, 8);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(37, 33);
            btnToggle.TabIndex = 3;
            btnToggle.UseVisualStyleBackColor = true;
            btnToggle.Click += btnToggle_Click;
            // 
            // btnProfile
            // 
            btnProfile.BackgroundImage = (Image)resources.GetObject("btnProfile.BackgroundImage");
            btnProfile.BackgroundImageLayout = ImageLayout.Center;
            btnProfile.Dock = DockStyle.Right;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI", 10F);
            btnProfile.Location = new Point(1067, 0);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(42, 46);
            btnProfile.TabIndex = 3;
            btnProfile.UseVisualStyleBackColor = true;
            // 
            // btnNotifile
            // 
            btnNotifile.BackgroundImage = (Image)resources.GetObject("btnNotifile.BackgroundImage");
            btnNotifile.BackgroundImageLayout = ImageLayout.Center;
            btnNotifile.Dock = DockStyle.Right;
            btnNotifile.FlatAppearance.BorderSize = 0;
            btnNotifile.FlatStyle = FlatStyle.Flat;
            btnNotifile.Font = new Font("Segoe UI", 10F);
            btnNotifile.Location = new Point(1109, 0);
            btnNotifile.Name = "btnNotifile";
            btnNotifile.Size = new Size(42, 46);
            btnNotifile.TabIndex = 3;
            btnNotifile.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.BackgroundImage = (Image)resources.GetObject("btnExit.BackgroundImage");
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F);
            btnExit.Location = new Point(1151, 0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(42, 46);
            btnExit.TabIndex = 3;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lbAdmin
            // 
            lbAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lbAdmin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbAdmin.ForeColor = Color.White;
            lbAdmin.Location = new Point(12, 7);
            lbAdmin.Name = "lbAdmin";
            lbAdmin.Size = new Size(145, 31);
            lbAdmin.TabIndex = 2;
            lbAdmin.Text = "Admin Dashboard";
            lbAdmin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnContrlMain
            // 

            pnContrlMain.Dock = DockStyle.Fill;
            pnContrlMain.Location = new Point(200, 46);
            pnContrlMain.Name = "pnContrlMain";
            pnContrlMain.Size = new Size(993, 509);
            pnContrlMain.TabIndex = 2;
          
            // 
            // flpMenu
            // 
            flpMenu.BackColor = Color.FromArgb(164, 204, 245);
            flpMenu.Controls.Add(btnDashboard);
            flpMenu.Controls.Add(btnTeachers);
            flpMenu.Controls.Add(btnStudents);
            flpMenu.Controls.Add(btnClasses);
            flpMenu.Controls.Add(btnPayments);
            flpMenu.Controls.Add(btnDayTime);
            flpMenu.Controls.Add(btnReport);
            flpMenu.Controls.Add(btnSetting);
            flpMenu.Dock = DockStyle.Left;
            flpMenu.Location = new Point(0, 46);
            flpMenu.Name = "flpMenu";
            flpMenu.Size = new Size(200, 509);
            flpMenu.TabIndex = 3;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.BackColor = Color.FromArgb(164, 204, 245);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(33, 32, 32);
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(3, 3);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(197, 55);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnTeachers
            // 
            btnTeachers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnTeachers.BackColor = Color.FromArgb(164, 204, 245);
            btnTeachers.FlatAppearance.BorderSize = 0;
            btnTeachers.FlatStyle = FlatStyle.Flat;
            btnTeachers.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnTeachers.ForeColor = Color.FromArgb(33, 32, 32);
            btnTeachers.Image = (Image)resources.GetObject("btnTeachers.Image");
            btnTeachers.ImageAlign = ContentAlignment.MiddleLeft;
            btnTeachers.Location = new Point(3, 64);
            btnTeachers.Name = "btnTeachers";
            btnTeachers.Size = new Size(197, 55);
            btnTeachers.TabIndex = 0;
            btnTeachers.Text = "Quản lý giáo viên";
            btnTeachers.TextAlign = ContentAlignment.MiddleLeft;
            btnTeachers.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTeachers.UseVisualStyleBackColor = false;
            btnTeachers.Click += btnTeachers_Click;
            // 
            // btnStudents
            // 
            btnStudents.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnStudents.BackColor = Color.FromArgb(164, 204, 245);
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnStudents.ForeColor = Color.FromArgb(33, 32, 32);
            btnStudents.Image = (Image)resources.GetObject("btnStudents.Image");
            btnStudents.ImageAlign = ContentAlignment.MiddleLeft;
            btnStudents.Location = new Point(3, 125);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(197, 55);
            btnStudents.TabIndex = 0;
            btnStudents.Text = "Quản lý học sinh";
            btnStudents.TextAlign = ContentAlignment.MiddleLeft;
            btnStudents.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnClasses
            // 
            btnClasses.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnClasses.BackColor = Color.FromArgb(164, 204, 245);
            btnClasses.FlatAppearance.BorderSize = 0;
            btnClasses.FlatStyle = FlatStyle.Flat;
            btnClasses.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnClasses.ForeColor = Color.FromArgb(33, 32, 32);
            btnClasses.Image = (Image)resources.GetObject("btnClasses.Image");
            btnClasses.ImageAlign = ContentAlignment.MiddleLeft;
            btnClasses.Location = new Point(3, 186);
            btnClasses.Name = "btnClasses";
            btnClasses.Size = new Size(197, 55);
            btnClasses.TabIndex = 0;
            btnClasses.Text = "Quản lý lớp học";
            btnClasses.TextAlign = ContentAlignment.MiddleLeft;
            btnClasses.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClasses.UseVisualStyleBackColor = false;
            btnClasses.Click += btnClasses_Click;
            // 
            // btnPayments
            // 
            btnPayments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnPayments.BackColor = Color.FromArgb(164, 204, 245);
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnPayments.ForeColor = Color.FromArgb(33, 32, 32);
            btnPayments.Image = (Image)resources.GetObject("btnPayments.Image");
            btnPayments.ImageAlign = ContentAlignment.MiddleLeft;
            btnPayments.Location = new Point(3, 247);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(197, 55);
            btnPayments.TabIndex = 0;
            btnPayments.Text = "Thu học phí";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnDayTime
            // 
            btnDayTime.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDayTime.BackColor = Color.FromArgb(164, 204, 245);
            btnDayTime.FlatAppearance.BorderSize = 0;
            btnDayTime.FlatStyle = FlatStyle.Flat;
            btnDayTime.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnDayTime.ForeColor = Color.FromArgb(33, 32, 32);
            btnDayTime.Image = (Image)resources.GetObject("btnDayTime.Image");
            btnDayTime.ImageAlign = ContentAlignment.MiddleLeft;
            btnDayTime.Location = new Point(3, 308);
            btnDayTime.Name = "btnDayTime";
            btnDayTime.Size = new Size(197, 55);
            btnDayTime.TabIndex = 0;
            btnDayTime.Text = "Thời khóa biểu";
            btnDayTime.TextAlign = ContentAlignment.MiddleLeft;
            btnDayTime.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDayTime.UseVisualStyleBackColor = false;
            btnDayTime.Click += btnDayTime_Click;
            // 
            // btnReport
            // 
            btnReport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnReport.BackColor = Color.FromArgb(164, 204, 245);
            btnReport.FlatAppearance.BorderSize = 0;
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnReport.ForeColor = Color.FromArgb(33, 32, 32);
            btnReport.Image = (Image)resources.GetObject("btnReport.Image");
            btnReport.ImageAlign = ContentAlignment.MiddleLeft;
            btnReport.Location = new Point(3, 369);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(197, 55);
            btnReport.TabIndex = 0;
            btnReport.Text = "Báo cáo";
            btnReport.TextAlign = ContentAlignment.MiddleLeft;
            btnReport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += btnReport_Click;
            // 
            // btnSetting
            // 
            btnSetting.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSetting.BackColor = Color.FromArgb(164, 204, 245);
            btnSetting.FlatAppearance.BorderSize = 0;
            btnSetting.FlatStyle = FlatStyle.Flat;
            btnSetting.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnSetting.ForeColor = Color.FromArgb(33, 32, 32);
            btnSetting.Image = (Image)resources.GetObject("btnSetting.Image");
            btnSetting.ImageAlign = ContentAlignment.MiddleLeft;
            btnSetting.Location = new Point(3, 430);
            btnSetting.Name = "btnSetting";
            btnSetting.Size = new Size(197, 55);
            btnSetting.TabIndex = 0;
            btnSetting.Text = "Hệ thống";
            btnSetting.TextAlign = ContentAlignment.MiddleLeft;
            btnSetting.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSetting.UseVisualStyleBackColor = false;
            btnSetting.Click += btnSetting_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1193, 555);
            Controls.Add(pnContrlMain);
            Controls.Add(flpMenu);
            Controls.Add(panel2);
            Name = "FrmMain";
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            panel2.ResumeLayout(false);
            pnContrlMain.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel pnContrlMain;
        private Label lbAdmin;
        private FlowLayoutPanel flpMenu;
        private Button btnDashboard;
        private Button btnTeachers;
        private Button btnStudents;
        private Button btnClasses;
        private Button btnPayments;
        private Button btnDayTime;
        private Button btnReport;
        private Button btnExit;
        private Button btnProfile;
        private Button btnNotifile;
        private Button btnSetting;
        private Button btnToggle;
        
    }
}