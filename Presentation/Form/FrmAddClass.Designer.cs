namespace EducationApplication.Presentation.Form
{
    partial class FrmAddClass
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAddClass));
            dtpkStartDate = new DateTimePicker();
            btnSave = new Button();
            btnHuy = new Button();
            tbStatus = new TextBox();
            tbMaxStudent = new TextBox();
            tbLichHoc = new TextBox();
            tbRoom = new TextBox();
            tbCourse = new TextBox();
            tbLevel = new TextBox();
            tbClassName = new TextBox();
            tbClassId = new TextBox();
            label12 = new Label();
            label10 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpkEndDate = new DateTimePicker();
            SuspendLayout();
            // 
            // dtpkStartDate
            // 
            dtpkStartDate.CalendarFont = new Font("Segoe UI", 11F);
            dtpkStartDate.CustomFormat = "dd/MM/yyyy";
            dtpkStartDate.Font = new Font("Segoe UI", 11F);
            dtpkStartDate.Format = DateTimePickerFormat.Custom;
            dtpkStartDate.Location = new Point(226, 284);
            dtpkStartDate.Name = "dtpkStartDate";
            dtpkStartDate.Size = new Size(160, 27);
            dtpkStartDate.TabIndex = 39;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(52, 152, 219);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.Location = new Point(429, 484);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(138, 45);
            btnSave.TabIndex = 37;
            btnSave.Text = "Lưu";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(52, 152, 219);
            btnHuy.BackgroundImageLayout = ImageLayout.Zoom;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = Color.White;
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(208, 484);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(138, 45);
            btnHuy.TabIndex = 38;
            btnHuy.Text = "Hủy";
            btnHuy.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // tbStatus
            // 
            tbStatus.Font = new Font("Segoe UI", 11F);
            tbStatus.Location = new Point(226, 426);
            tbStatus.Name = "tbStatus";
            tbStatus.Size = new Size(447, 27);
            tbStatus.TabIndex = 36;
            // 
            // tbMaxStudent
            // 
            tbMaxStudent.Font = new Font("Segoe UI", 11F);
            tbMaxStudent.Location = new Point(226, 378);
            tbMaxStudent.Name = "tbMaxStudent";
            tbMaxStudent.Size = new Size(447, 27);
            tbMaxStudent.TabIndex = 35;
            // 
            // tbLichHoc
            // 
            tbLichHoc.Font = new Font("Segoe UI", 11F);
            tbLichHoc.Location = new Point(226, 242);
            tbLichHoc.Name = "tbLichHoc";
            tbLichHoc.Size = new Size(447, 27);
            tbLichHoc.TabIndex = 33;
            // 
            // tbRoom
            // 
            tbRoom.Font = new Font("Segoe UI", 11F);
            tbRoom.Location = new Point(226, 196);
            tbRoom.Name = "tbRoom";
            tbRoom.Size = new Size(447, 27);
            tbRoom.TabIndex = 32;
            // 
            // tbCourse
            // 
            tbCourse.Font = new Font("Segoe UI", 11F);
            tbCourse.Location = new Point(226, 150);
            tbCourse.Name = "tbCourse";
            tbCourse.Size = new Size(447, 27);
            tbCourse.TabIndex = 30;
            // 
            // tbLevel
            // 
            tbLevel.Font = new Font("Segoe UI", 11F);
            tbLevel.Location = new Point(226, 104);
            tbLevel.Name = "tbLevel";
            tbLevel.Size = new Size(447, 27);
            tbLevel.TabIndex = 29;
            // 
            // tbClassName
            // 
            tbClassName.Font = new Font("Segoe UI", 11F);
            tbClassName.Location = new Point(226, 58);
            tbClassName.Name = "tbClassName";
            tbClassName.Size = new Size(447, 27);
            tbClassName.TabIndex = 28;
            // 
            // tbClassId
            // 
            tbClassId.Font = new Font("Segoe UI", 11F);
            tbClassId.Location = new Point(226, 12);
            tbClassId.Name = "tbClassId";
            tbClassId.ReadOnly = true;
            tbClassId.Size = new Size(447, 27);
            tbClassId.TabIndex = 31;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(83, 427);
            label12.Name = "label12";
            label12.Size = new Size(78, 20);
            label12.TabIndex = 26;
            label12.Text = "Trạng thái:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F);
            label10.Location = new Point(83, 381);
            label10.Name = "label10";
            label10.Size = new Size(128, 20);
            label10.TabIndex = 25;
            label10.Text = "Số lượng học viên";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(83, 335);
            label8.Name = "label8";
            label8.Size = new Size(100, 20);
            label8.TabIndex = 24;
            label8.Text = "Ngày kết thúc";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(83, 289);
            label7.Name = "label7";
            label7.Size = new Size(106, 20);
            label7.TabIndex = 23;
            label7.Text = "Ngày bắt đầu: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(83, 243);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 22;
            label6.Text = "Lịch học:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(83, 197);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 21;
            label5.Text = "Phòng";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(83, 151);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 20;
            label4.Text = "Khóa học:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(83, 105);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 19;
            label3.Text = "Levels";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(83, 59);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 27;
            label2.Text = "Tên lớp:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(83, 13);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 18;
            label1.Text = "Mã lớp:";
            // 
            // dtpkEndDate
            // 
            dtpkEndDate.CalendarFont = new Font("Segoe UI", 11F);
            dtpkEndDate.CustomFormat = "dd/MM/yyyy";
            dtpkEndDate.Font = new Font("Segoe UI", 11F);
            dtpkEndDate.Format = DateTimePickerFormat.Custom;
            dtpkEndDate.Location = new Point(226, 330);
            dtpkEndDate.Name = "dtpkEndDate";
            dtpkEndDate.Size = new Size(160, 27);
            dtpkEndDate.TabIndex = 39;
            // 
            // FrmAddClass
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 561);
            Controls.Add(dtpkEndDate);
            Controls.Add(dtpkStartDate);
            Controls.Add(btnSave);
            Controls.Add(btnHuy);
            Controls.Add(tbStatus);
            Controls.Add(tbMaxStudent);
            Controls.Add(tbLichHoc);
            Controls.Add(tbRoom);
            Controls.Add(tbCourse);
            Controls.Add(tbLevel);
            Controls.Add(tbClassName);
            Controls.Add(tbClassId);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAddClass";
            Text = "Thêm lớp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpkStartDate;
        private Button btnSave;
        private Button btnHuy;
        private TextBox tbStatus;
        private TextBox tbMaxStudent;
        private TextBox tbLichHoc;
        private TextBox tbRoom;
        private TextBox tbCourse;
        private TextBox tbLevel;
        private TextBox tbClassName;
        private TextBox tbClassId;
        private Label label12;
        private Label label10;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpkEndDate;
    }
}