namespace EducationApplication.Presentation.UC
{
    partial class ucDashboard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel2 = new Panel();
            lbSLHocVien = new Label();
            label1 = new Label();
            panel1 = new Panel();
            lbDangKyMoi = new Label();
            label2 = new Label();
            panel3 = new Panel();
            lbSoLop = new Label();
            label3 = new Label();
            panel4 = new Panel();
            lbDoanhThu = new Label();
            label4 = new Label();
            zgRevenue = new ZedGraph.ZedGraphControl();
            zgStudents = new ZedGraph.ZedGraphControl();
            zgAttendance = new ZedGraph.ZedGraphControl();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(167, 208, 227);
            panel2.Controls.Add(lbSLHocVien);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(13, 13);
            panel2.Name = "panel2";
            panel2.Size = new Size(223, 114);
            panel2.TabIndex = 1;
            // 
            // lbSLHocVien
            // 
            lbSLHocVien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbSLHocVien.ForeColor = Color.White;
            lbSLHocVien.Location = new Point(-1, 63);
            lbSLHocVien.Name = "lbSLHocVien";
            lbSLHocVien.Size = new Size(221, 20);
            lbSLHocVien.TabIndex = 0;
            lbSLHocVien.Text = "0";
            lbSLHocVien.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(7, 22);
            label1.Name = "label1";
            label1.Size = new Size(213, 20);
            label1.TabIndex = 0;
            label1.Text = "Số học viên đang học";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(184, 230, 225);
            panel1.Controls.Add(lbDangKyMoi);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(242, 13);
            panel1.Name = "panel1";
            panel1.Size = new Size(223, 114);
            panel1.TabIndex = 1;
            // 
            // lbDangKyMoi
            // 
            lbDangKyMoi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbDangKyMoi.ForeColor = Color.White;
            lbDangKyMoi.Location = new Point(0, 63);
            lbDangKyMoi.Name = "lbDangKyMoi";
            lbDangKyMoi.Size = new Size(221, 20);
            lbDangKyMoi.TabIndex = 0;
            lbDangKyMoi.Text = "0";
            lbDangKyMoi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(8, 22);
            label2.Name = "label2";
            label2.Size = new Size(212, 20);
            label2.TabIndex = 0;
            label2.Text = "Học viên đăng ký mới";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(215, 215, 250);
            panel3.Controls.Add(lbSoLop);
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(471, 13);
            panel3.Name = "panel3";
            panel3.Size = new Size(223, 114);
            panel3.TabIndex = 1;
            // 
            // lbSoLop
            // 
            lbSoLop.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbSoLop.ForeColor = Color.White;
            lbSoLop.Location = new Point(0, 63);
            lbSoLop.Name = "lbSoLop";
            lbSoLop.Size = new Size(221, 20);
            lbSoLop.TabIndex = 0;
            lbSoLop.Text = "0";
            lbSoLop.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, 22);
            label3.Name = "label3";
            label3.Size = new Size(217, 20);
            label3.TabIndex = 0;
            label3.Text = "Số lớp đang mở";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(188, 236, 224);
            panel4.Controls.Add(lbDoanhThu);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(700, 13);
            panel4.Name = "panel4";
            panel4.Size = new Size(226, 114);
            panel4.TabIndex = 1;
            // 
            // lbDoanhThu
            // 
            lbDoanhThu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbDoanhThu.ForeColor = Color.White;
            lbDoanhThu.Location = new Point(0, 63);
            lbDoanhThu.Name = "lbDoanhThu";
            lbDoanhThu.Size = new Size(221, 20);
            lbDoanhThu.TabIndex = 0;
            lbDoanhThu.Text = "0";
            lbDoanhThu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(3, 22);
            label4.Name = "label4";
            label4.Size = new Size(218, 20);
            label4.TabIndex = 0;
            label4.Text = "Doanh thu tháng";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // zgRevenue
            // 
            tableLayoutPanel1.SetColumnSpan(zgRevenue, 4);
            zgRevenue.Dock = DockStyle.Fill;
            zgRevenue.Location = new Point(20, 140);
            zgRevenue.Margin = new Padding(10);
            zgRevenue.Name = "zgRevenue";
            zgRevenue.ScrollGrace = 0D;
            zgRevenue.ScrollMaxX = 0D;
            zgRevenue.ScrollMaxY = 0D;
            zgRevenue.ScrollMaxY2 = 0D;
            zgRevenue.ScrollMinX = 0D;
            zgRevenue.ScrollMinY = 0D;
            zgRevenue.ScrollMinY2 = 0D;
            zgRevenue.Size = new Size(899, 161);
            zgRevenue.TabIndex = 2;
            zgRevenue.UseExtendedPrintDialog = true;
            // 
            // zgStudents
            // 
            tableLayoutPanel1.SetColumnSpan(zgStudents, 2);
            zgStudents.Dock = DockStyle.Fill;
            zgStudents.Location = new Point(20, 321);
            zgStudents.Margin = new Padding(10);
            zgStudents.Name = "zgStudents";
            zgStudents.ScrollGrace = 0D;
            zgStudents.ScrollMaxX = 0D;
            zgStudents.ScrollMaxY = 0D;
            zgStudents.ScrollMaxY2 = 0D;
            zgStudents.ScrollMinX = 0D;
            zgStudents.ScrollMinY = 0D;
            zgStudents.ScrollMinY2 = 0D;
            zgStudents.Size = new Size(438, 161);
            zgStudents.TabIndex = 2;
            zgStudents.UseExtendedPrintDialog = true;
            // 
            // zgAttendance
            // 
            tableLayoutPanel1.SetColumnSpan(zgAttendance, 2);
            zgAttendance.Dock = DockStyle.Fill;
            zgAttendance.Location = new Point(478, 321);
            zgAttendance.Margin = new Padding(10);
            zgAttendance.Name = "zgAttendance";
            zgAttendance.ScrollGrace = 0D;
            zgAttendance.ScrollMaxX = 0D;
            zgAttendance.ScrollMaxY = 0D;
            zgAttendance.ScrollMaxY2 = 0D;
            zgAttendance.ScrollMinX = 0D;
            zgAttendance.ScrollMinY = 0D;
            zgAttendance.ScrollMinY2 = 0D;
            zgAttendance.Size = new Size(441, 161);
            zgAttendance.TabIndex = 2;
            zgAttendance.UseExtendedPrintDialog = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(zgAttendance, 2, 2);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Controls.Add(zgStudents, 0, 2);
            tableLayoutPanel1.Controls.Add(panel3, 2, 0);
            tableLayoutPanel1.Controls.Add(zgRevenue, 0, 1);
            tableLayoutPanel1.Controls.Add(panel4, 3, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(939, 502);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "ucDashboard";
            Size = new Size(939, 502);
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private ZedGraph.ZedGraphControl zgRevenue;
        private Label lbSLHocVien;
        private Label label1;
        private Label lbDangKyMoi;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lbSoLop;
        private Label lbDoanhThu;
        private ZedGraph.ZedGraphControl zgStudents;
        private ZedGraph.ZedGraphControl zgAttendance;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
