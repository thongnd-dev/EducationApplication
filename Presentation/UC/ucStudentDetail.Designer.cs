namespace EducationApplication.Presentation.UC
{
    partial class ucStudentDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucStudentDetail));
            panel1 = new Panel();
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
            lbPhuHuynh = new Label();
            lbDiaChi = new Label();
            lbEmail = new Label();
            lbPhone = new Label();
            lbGioiTinh = new Label();
            lbNgaySinh = new Label();
            lbHoTen = new Label();
            lbMaHocVien = new Label();
            label1 = new Label();
            panel2 = new Panel();
            cbClass = new ComboBox();
            btnAddCourse = new Button();
            dgvLSKhoaHoc = new DataGridView();
            label12 = new Label();
            label9 = new Label();
            panel3 = new Panel();
            btnThuHocPhi = new Button();
            dgvLSThuPhi = new DataGridView();
            label10 = new Label();
            panel4 = new Panel();
            dgvKetQua = new DataGridView();
            label11 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLSKhoaHoc).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLSThuPhi).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(188, 236, 224);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnDanhGia);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lbPhuHuynh);
            panel1.Controls.Add(lbDiaChi);
            panel1.Controls.Add(lbEmail);
            panel1.Controls.Add(lbPhone);
            panel1.Controls.Add(lbGioiTinh);
            panel1.Controls.Add(lbNgaySinh);
            panel1.Controls.Add(lbHoTen);
            panel1.Controls.Add(lbMaHocVien);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(509, 267);
            panel1.TabIndex = 1;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(192, 255, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10F);
            btnSua.Location = new Point(87, 225);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(76, 30);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnDanhGia
            // 
            btnDanhGia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDanhGia.BackColor = Color.FromArgb(192, 255, 192);
            btnDanhGia.FlatStyle = FlatStyle.Flat;
            btnDanhGia.Font = new Font("Segoe UI", 10F);
            btnDanhGia.Location = new Point(7, 225);
            btnDanhGia.Name = "btnDanhGia";
            btnDanhGia.Size = new Size(76, 30);
            btnDanhGia.TabIndex = 3;
            btnDanhGia.Text = "Đánh giá";
            btnDanhGia.UseVisualStyleBackColor = false;
            btnDanhGia.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 44);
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
            label8.Location = new Point(188, 225);
            label8.Name = "label8";
            label8.Size = new Size(83, 20);
            label8.TabIndex = 0;
            label8.Text = "Phụ huynh: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(188, 195);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 0;
            label7.Text = "Địa chỉ: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(188, 165);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 0;
            label6.Text = "Email:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(188, 135);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 0;
            label5.Text = "Phone:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(188, 105);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 0;
            label4.Text = "Giới tính: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(188, 75);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 0;
            label3.Text = "Ngày sinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(188, 45);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 0;
            label2.Text = "Họ tên: ";
            // 
            // lbPhuHuynh
            // 
            lbPhuHuynh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbPhuHuynh.Font = new Font("Segoe UI", 11F);
            lbPhuHuynh.Location = new Point(287, 225);
            lbPhuHuynh.Name = "lbPhuHuynh";
            lbPhuHuynh.Size = new Size(220, 20);
            lbPhuHuynh.TabIndex = 0;
            lbPhuHuynh.Text = "-";
            // 
            // lbDiaChi
            // 
            lbDiaChi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbDiaChi.Font = new Font("Segoe UI", 11F);
            lbDiaChi.Location = new Point(287, 195);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(220, 20);
            lbDiaChi.TabIndex = 0;
            lbDiaChi.Text = "-";
            // 
            // lbEmail
            // 
            lbEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbEmail.Font = new Font("Segoe UI", 11F);
            lbEmail.Location = new Point(287, 165);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(220, 20);
            lbEmail.TabIndex = 0;
            lbEmail.Text = "-";
            // 
            // lbPhone
            // 
            lbPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbPhone.Font = new Font("Segoe UI", 11F);
            lbPhone.Location = new Point(287, 135);
            lbPhone.Name = "lbPhone";
            lbPhone.Size = new Size(220, 20);
            lbPhone.TabIndex = 0;
            lbPhone.Text = "-";
            // 
            // lbGioiTinh
            // 
            lbGioiTinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbGioiTinh.Font = new Font("Segoe UI", 11F);
            lbGioiTinh.Location = new Point(287, 105);
            lbGioiTinh.Name = "lbGioiTinh";
            lbGioiTinh.Size = new Size(220, 20);
            lbGioiTinh.TabIndex = 0;
            lbGioiTinh.Text = "-";
            // 
            // lbNgaySinh
            // 
            lbNgaySinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbNgaySinh.Font = new Font("Segoe UI", 11F);
            lbNgaySinh.Location = new Point(287, 75);
            lbNgaySinh.Name = "lbNgaySinh";
            lbNgaySinh.Size = new Size(220, 20);
            lbNgaySinh.TabIndex = 0;
            lbNgaySinh.Text = "-";
            // 
            // lbHoTen
            // 
            lbHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbHoTen.Font = new Font("Segoe UI", 11F);
            lbHoTen.Location = new Point(287, 45);
            lbHoTen.Name = "lbHoTen";
            lbHoTen.Size = new Size(220, 20);
            lbHoTen.TabIndex = 0;
            lbHoTen.Text = "-";
            // 
            // lbMaHocVien
            // 
            lbMaHocVien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbMaHocVien.Font = new Font("Segoe UI", 11F);
            lbMaHocVien.Location = new Point(287, 15);
            lbMaHocVien.Name = "lbMaHocVien";
            lbMaHocVien.Size = new Size(220, 20);
            lbMaHocVien.TabIndex = 0;
            lbMaHocVien.Text = "-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(188, 15);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã học viên:";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(215, 245, 233);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(cbClass);
            panel2.Controls.Add(btnAddCourse);
            panel2.Controls.Add(dgvLSKhoaHoc);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(518, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(549, 268);
            panel2.TabIndex = 2;
            // 
            // cbClass
            // 
            cbClass.Font = new Font("Segoe UI", 11F);
            cbClass.FormattingEnabled = true;
            cbClass.Location = new Point(105, 46);
            cbClass.Name = "cbClass";
            cbClass.Size = new Size(205, 28);
            cbClass.TabIndex = 4;
            // 
            // btnAddCourse
            // 
            btnAddCourse.BackColor = Color.FromArgb(192, 255, 192);
            btnAddCourse.FlatStyle = FlatStyle.Flat;
            btnAddCourse.Font = new Font("Segoe UI", 10F);
            btnAddCourse.Location = new Point(317, 44);
            btnAddCourse.Name = "btnAddCourse";
            btnAddCourse.Size = new Size(118, 30);
            btnAddCourse.TabIndex = 3;
            btnAddCourse.Text = "Thêm khóa học";
            btnAddCourse.UseVisualStyleBackColor = false;
            btnAddCourse.Click += btnAddCourse_Click;
            // 
            // dgvLSKhoaHoc
            // 
            dgvLSKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvLSKhoaHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLSKhoaHoc.Location = new Point(3, 94);
            dgvLSKhoaHoc.Name = "dgvLSKhoaHoc";
            dgvLSKhoaHoc.Size = new Size(541, 169);
            dgvLSKhoaHoc.TabIndex = 2;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(15, 49);
            label12.Name = "label12";
            label12.Size = new Size(74, 20);
            label12.TabIndex = 0;
            label12.Text = "Khóa học:";
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label9.Location = new Point(15, 12);
            label9.Name = "label9";
            label9.Size = new Size(270, 20);
            label9.TabIndex = 1;
            label9.Text = "Lịch sử các khóa học";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel3.BackColor = Color.Aquamarine;
            panel3.Controls.Add(btnThuHocPhi);
            panel3.Controls.Add(dgvLSThuPhi);
            panel3.Controls.Add(label10);
            panel3.Location = new Point(0, 273);
            panel3.Name = "panel3";
            panel3.Size = new Size(508, 272);
            panel3.TabIndex = 3;
            // 
            // btnThuHocPhi
            // 
            btnThuHocPhi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThuHocPhi.BackColor = Color.FromArgb(192, 255, 192);
            btnThuHocPhi.FlatStyle = FlatStyle.Flat;
            btnThuHocPhi.Font = new Font("Segoe UI", 10F);
            btnThuHocPhi.Location = new Point(387, 8);
            btnThuHocPhi.Name = "btnThuHocPhi";
            btnThuHocPhi.Size = new Size(114, 30);
            btnThuHocPhi.TabIndex = 3;
            btnThuHocPhi.Text = "Thu học phí";
            btnThuHocPhi.UseVisualStyleBackColor = false;
            // 
            // dgvLSThuPhi
            // 
            dgvLSThuPhi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLSThuPhi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLSThuPhi.Location = new Point(8, 43);
            dgvLSThuPhi.Name = "dgvLSThuPhi";
            dgvLSThuPhi.Size = new Size(493, 222);
            dgvLSThuPhi.TabIndex = 2;
            // 
            // label10
            // 
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label10.Location = new Point(16, 13);
            label10.Name = "label10";
            label10.Size = new Size(406, 20);
            label10.TabIndex = 1;
            label10.Text = "Lịch sử thu phí";
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.Aquamarine;
            panel4.Controls.Add(dgvKetQua);
            panel4.Controls.Add(label11);
            panel4.Location = new Point(518, 274);
            panel4.Name = "panel4";
            panel4.Size = new Size(549, 272);
            panel4.TabIndex = 3;
            // 
            // dgvKetQua
            // 
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Location = new Point(8, 43);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.Size = new Size(534, 222);
            dgvKetQua.TabIndex = 2;
            // 
            // label11
            // 
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label11.Location = new Point(16, 13);
            label11.Name = "label11";
            label11.Size = new Size(187, 20);
            label11.TabIndex = 1;
            label11.Text = "Kết quả học tập";
            // 
            // ucStudentDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucStudentDetail";
            Size = new Size(1067, 548);
            Load += ucStudentDetail_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLSKhoaHoc).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLSThuPhi).EndInit();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label8;
        private Label lbPhuHuynh;
        private Label lbDiaChi;
        private Label lbEmail;
        private Label lbPhone;
        private Label lbGioiTinh;
        private Label lbNgaySinh;
        private Label lbHoTen;
        private Label lbMaHocVien;
        private Panel panel2;
        private Label label9;
        private Button btnAddCourse;
        private DataGridView dgvLSKhoaHoc;
        private Panel panel3;
        private Label label10;
        private Button btnThuHocPhi;
        private DataGridView dgvLSThuPhi;
        private Panel panel4;
        private DataGridView dgvKetQua;
        private Label label11;
        private Button btnSua;
        private Button btnDanhGia;
        private ComboBox cbClass;
        private Label label12;
    }
}
