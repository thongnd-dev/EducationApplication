namespace EducationApplication.Presentation.UC
{
    partial class ucTeacherDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucTeacherDetail));
            btnSua = new Button();
            btnDanhGia = new Button();
            pictureBox1 = new PictureBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lbLevels = new Label();
            lbTinChi = new Label();
            lbBangCap = new Label();
            lbDiaChiTeacher = new Label();
            lbMail = new Label();
            lbDienThoai = new Label();
            lbHoTen = new Label();
            lbMaGiaoVien = new Label();
            label1 = new Label();
            panel1 = new Panel();
            label12 = new Label();
            label10 = new Label();
            lbTrangThai = new Label();
            lbNgayBatDau = new Label();
            label9 = new Label();
            panel2 = new Panel();
            btnAddClass = new Button();
            cbClasses = new ComboBox();
            dgvTeacherClass = new DataGridView();
            label11 = new Label();
            label13 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeacherClass).BeginInit();
            SuspendLayout();
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(192, 255, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10F);
            btnSua.Location = new Point(357, 478);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(76, 30);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnDanhGia
            // 
            btnDanhGia.BackColor = Color.FromArgb(192, 255, 192);
            btnDanhGia.FlatStyle = FlatStyle.Flat;
            btnDanhGia.Font = new Font("Segoe UI", 10F);
            btnDanhGia.Location = new Point(240, 478);
            btnDanhGia.Name = "btnDanhGia";
            btnDanhGia.Size = new Size(76, 30);
            btnDanhGia.TabIndex = 3;
            btnDanhGia.Text = "Đánh giá";
            btnDanhGia.UseVisualStyleBackColor = false;
            btnDanhGia.Click += btnDanhGia_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(16, 126);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(148, 141);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(188, 339);
            label8.Name = "label8";
            label8.Size = new Size(52, 20);
            label8.TabIndex = 0;
            label8.Text = "Levels:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(188, 296);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 0;
            label7.Text = "Tín chỉ:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(188, 253);
            label6.Name = "label6";
            label6.Size = new Size(74, 20);
            label6.TabIndex = 0;
            label6.Text = "Bằng cấp:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(188, 210);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 0;
            label5.Text = "Địa chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(188, 167);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 0;
            label4.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(188, 124);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 0;
            label3.Text = "Điện thoại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(188, 81);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 0;
            label2.Text = "Họ tên: ";
            // 
            // lbLevels
            // 
            lbLevels.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbLevels.Font = new Font("Segoe UI", 11F);
            lbLevels.Location = new Point(294, 339);
            lbLevels.Name = "lbLevels";
            lbLevels.Size = new Size(246, 20);
            lbLevels.TabIndex = 0;
            lbLevels.Text = "-";
            // 
            // lbTinChi
            // 
            lbTinChi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbTinChi.Font = new Font("Segoe UI", 11F);
            lbTinChi.Location = new Point(294, 296);
            lbTinChi.Name = "lbTinChi";
            lbTinChi.Size = new Size(246, 20);
            lbTinChi.TabIndex = 0;
            lbTinChi.Text = "-";
            // 
            // lbBangCap
            // 
            lbBangCap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbBangCap.Font = new Font("Segoe UI", 11F);
            lbBangCap.Location = new Point(294, 253);
            lbBangCap.Name = "lbBangCap";
            lbBangCap.Size = new Size(246, 20);
            lbBangCap.TabIndex = 0;
            lbBangCap.Text = "-";
            // 
            // lbDiaChiTeacher
            // 
            lbDiaChiTeacher.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbDiaChiTeacher.Font = new Font("Segoe UI", 11F);
            lbDiaChiTeacher.Location = new Point(294, 210);
            lbDiaChiTeacher.Name = "lbDiaChiTeacher";
            lbDiaChiTeacher.Size = new Size(246, 20);
            lbDiaChiTeacher.TabIndex = 0;
            lbDiaChiTeacher.Text = "-";
            // 
            // lbMail
            // 
            lbMail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbMail.Font = new Font("Segoe UI", 11F);
            lbMail.Location = new Point(294, 167);
            lbMail.Name = "lbMail";
            lbMail.Size = new Size(246, 20);
            lbMail.TabIndex = 0;
            lbMail.Text = "-";
            // 
            // lbDienThoai
            // 
            lbDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbDienThoai.Font = new Font("Segoe UI", 11F);
            lbDienThoai.Location = new Point(294, 124);
            lbDienThoai.Name = "lbDienThoai";
            lbDienThoai.Size = new Size(246, 20);
            lbDienThoai.TabIndex = 0;
            lbDienThoai.Text = "-";
            // 
            // lbHoTen
            // 
            lbHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbHoTen.Font = new Font("Segoe UI", 11F);
            lbHoTen.Location = new Point(294, 81);
            lbHoTen.Name = "lbHoTen";
            lbHoTen.Size = new Size(246, 20);
            lbHoTen.TabIndex = 0;
            lbHoTen.Text = "-";
            // 
            // lbMaGiaoVien
            // 
            lbMaGiaoVien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbMaGiaoVien.Font = new Font("Segoe UI", 11F);
            lbMaGiaoVien.Location = new Point(294, 38);
            lbMaGiaoVien.Name = "lbMaGiaoVien";
            lbMaGiaoVien.Size = new Size(246, 20);
            lbMaGiaoVien.TabIndex = 0;
            lbMaGiaoVien.Text = "-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(188, 38);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã giáo viên:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(188, 236, 224);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnDanhGia);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lbTrangThai);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lbNgayBatDau);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lbLevels);
            panel1.Controls.Add(lbTinChi);
            panel1.Controls.Add(lbBangCap);
            panel1.Controls.Add(lbDiaChiTeacher);
            panel1.Controls.Add(lbMail);
            panel1.Controls.Add(lbDienThoai);
            panel1.Controls.Add(lbHoTen);
            panel1.Controls.Add(lbMaGiaoVien);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(555, 536);
            panel1.TabIndex = 4;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(188, 425);
            label12.Name = "label12";
            label12.Size = new Size(78, 20);
            label12.TabIndex = 0;
            label12.Text = "Trạng thái:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F);
            label10.Location = new Point(188, 382);
            label10.Name = "label10";
            label10.Size = new Size(102, 20);
            label10.TabIndex = 0;
            label10.Text = "Ngày bắt đầu:";
            // 
            // lbTrangThai
            // 
            lbTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbTrangThai.Font = new Font("Segoe UI", 11F);
            lbTrangThai.Location = new Point(294, 425);
            lbTrangThai.Name = "lbTrangThai";
            lbTrangThai.Size = new Size(246, 20);
            lbTrangThai.TabIndex = 0;
            lbTrangThai.Text = "-";
            // 
            // lbNgayBatDau
            // 
            lbNgayBatDau.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbNgayBatDau.Font = new Font("Segoe UI", 11F);
            lbNgayBatDau.Location = new Point(294, 382);
            lbNgayBatDau.Name = "lbNgayBatDau";
            lbNgayBatDau.Size = new Size(246, 20);
            lbNgayBatDau.TabIndex = 0;
            lbNgayBatDau.Text = "-";
            // 
            // label9
            // 
            label9.BackColor = Color.FromArgb(188, 236, 250);
            label9.BorderStyle = BorderStyle.FixedSingle;
            label9.FlatStyle = FlatStyle.Flat;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label9.Location = new Point(-1, 0);
            label9.Name = "label9";
            label9.Size = new Size(555, 26);
            label9.TabIndex = 0;
            label9.Text = "Chi tiết giáo viên";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Aquamarine;
            panel2.Controls.Add(btnAddClass);
            panel2.Controls.Add(cbClasses);
            panel2.Controls.Add(dgvTeacherClass);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label13);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(555, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(535, 536);
            panel2.TabIndex = 5;
            // 
            // btnAddClass
            // 
            btnAddClass.BackColor = Color.FromArgb(192, 255, 192);
            btnAddClass.FlatStyle = FlatStyle.Flat;
            btnAddClass.Font = new Font("Segoe UI", 10F);
            btnAddClass.Location = new Point(284, 52);
            btnAddClass.Name = "btnAddClass";
            btnAddClass.Size = new Size(76, 30);
            btnAddClass.TabIndex = 3;
            btnAddClass.Text = "Thêm lớp";
            btnAddClass.UseVisualStyleBackColor = false;
            btnAddClass.Click += btnAddClass_Click;
            // 
            // cbClasses
            // 
            cbClasses.Font = new Font("Segoe UI", 11F);
            cbClasses.FormattingEnabled = true;
            cbClasses.Location = new Point(77, 54);
            cbClasses.Name = "cbClasses";
            cbClasses.Size = new Size(201, 28);
            cbClasses.TabIndex = 2;
            // 
            // dgvTeacherClass
            // 
            dgvTeacherClass.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTeacherClass.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTeacherClass.Location = new Point(3, 92);
            dgvTeacherClass.Name = "dgvTeacherClass";
            dgvTeacherClass.Size = new Size(529, 441);
            dgvTeacherClass.TabIndex = 1;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label11.BackColor = Color.FromArgb(127, 255, 250);
            label11.BorderStyle = BorderStyle.FixedSingle;
            label11.FlatStyle = FlatStyle.Flat;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label11.Location = new Point(0, 1);
            label11.Name = "label11";
            label11.Size = new Size(535, 26);
            label11.TabIndex = 0;
            label11.Text = "Phân công công việc";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11F);
            label13.Location = new Point(6, 57);
            label13.Name = "label13";
            label13.Size = new Size(65, 20);
            label13.TabIndex = 0;
            label13.Text = "Lớp học:";
            // 
            // ucTeacherDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucTeacherDetail";
            Size = new Size(1090, 536);
            Load += ucTeacherDetail_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeacherClass).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnSua;
        private Button btnDanhGia;
        private PictureBox pictureBox1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lbLevels;
        private Label lbTinChi;
        private Label lbBangCap;
        private Label lbDiaChiTeacher;
        private Label lbMail;
        private Label lbDienThoai;
        private Label lbHoTen;
        private Label lbMaGiaoVien;
        private Label label1;
        private Panel panel1;
        private Label label12;
        private Label label10;
        private Label lbTrangThai;
        private Label lbNgayBatDau;
        private Panel panel2;
        private Label label9;
        private DataGridView dgvTeacherClass;
        private Label label11;
        private ComboBox cbClasses;
        private Label label13;
        private Button btnAddClass;
    }
}
