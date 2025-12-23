namespace EducationApplication.Presentation.UC
{
    partial class ucPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucPayment));
            label9 = new Label();
            dgvStudentList = new DataGridView();
            tbSearch = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            tbNote = new TextBox();
            tbTotal = new TextBox();
            tbDiscount = new TextBox();
            tbAmount = new TextBox();
            tbClassName = new TextBox();
            tbStudentName = new TextBox();
            tbPaymentId = new TextBox();
            label12 = new Label();
            label10 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cbPhuongThuc = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            SuspendLayout();
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.BackColor = Color.FromArgb(188, 236, 250);
            label9.BorderStyle = BorderStyle.FixedSingle;
            label9.FlatStyle = FlatStyle.Flat;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label9.Location = new Point(434, 6);
            label9.Name = "label9";
            label9.Size = new Size(543, 26);
            label9.TabIndex = 11;
            label9.Text = "Thông tin thanh toán";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvStudentList
            // 
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Location = new Point(3, 42);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudentList.Size = new Size(413, 579);
            dgvStudentList.TabIndex = 10;
            dgvStudentList.VirtualMode = true;
            dgvStudentList.CellClick += dgvStudentList_CellClick;
            // 
            // tbSearch
            // 
            tbSearch.Font = new Font("Segoe UI", 11F);
            tbSearch.Location = new Point(3, 6);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderText = "Tìm tên học viên";
            tbSearch.Size = new Size(413, 27);
            tbSearch.TabIndex = 8;
            tbSearch.TextChanged += tbSearch_TextChanged;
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
            btnSave.Location = new Point(780, 532);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(138, 45);
            btnSave.TabIndex = 58;
            btnSave.Text = "Lưu";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(52, 152, 219);
            btnClear.BackgroundImageLayout = ImageLayout.Zoom;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Image = (Image)resources.GetObject("btnClear.Image");
            btnClear.Location = new Point(559, 532);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(138, 45);
            btnClear.TabIndex = 59;
            btnClear.Text = "Clear";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // tbNote
            // 
            tbNote.Font = new Font("Segoe UI", 11F);
            tbNote.Location = new Point(577, 473);
            tbNote.Name = "tbNote";
            tbNote.Size = new Size(447, 27);
            tbNote.TabIndex = 57;
            // 
            // tbTotal
            // 
            tbTotal.Font = new Font("Segoe UI", 11F);
            tbTotal.Location = new Point(577, 355);
            tbTotal.Name = "tbTotal";
            tbTotal.ReadOnly = true;
            tbTotal.Size = new Size(447, 27);
            tbTotal.TabIndex = 55;
            // 
            // tbDiscount
            // 
            tbDiscount.Font = new Font("Segoe UI", 11F);
            tbDiscount.Location = new Point(577, 296);
            tbDiscount.Name = "tbDiscount";
            tbDiscount.Size = new Size(447, 27);
            tbDiscount.TabIndex = 54;
            // 
            // tbAmount
            // 
            tbAmount.Font = new Font("Segoe UI", 11F);
            tbAmount.Location = new Point(577, 237);
            tbAmount.Name = "tbAmount";
            tbAmount.Size = new Size(447, 27);
            tbAmount.TabIndex = 52;
            // 
            // tbClassName
            // 
            tbClassName.Font = new Font("Segoe UI", 11F);
            tbClassName.Location = new Point(577, 178);
            tbClassName.Name = "tbClassName";
            tbClassName.Size = new Size(447, 27);
            tbClassName.TabIndex = 51;
            // 
            // tbStudentName
            // 
            tbStudentName.Font = new Font("Segoe UI", 11F);
            tbStudentName.Location = new Point(577, 119);
            tbStudentName.Name = "tbStudentName";
            tbStudentName.Size = new Size(447, 27);
            tbStudentName.TabIndex = 50;
            // 
            // tbPaymentId
            // 
            tbPaymentId.Font = new Font("Segoe UI", 11F);
            tbPaymentId.Location = new Point(577, 60);
            tbPaymentId.Name = "tbPaymentId";
            tbPaymentId.ReadOnly = true;
            tbPaymentId.Size = new Size(447, 27);
            tbPaymentId.TabIndex = 53;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(434, 474);
            label12.Name = "label12";
            label12.Size = new Size(61, 20);
            label12.TabIndex = 48;
            label12.Text = "Ghi chú:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F);
            label10.Location = new Point(434, 415);
            label10.Name = "label10";
            label10.Size = new Size(116, 20);
            label10.TabIndex = 47;
            label10.Text = "Phương thức TT:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(434, 356);
            label6.Name = "label6";
            label6.Size = new Size(43, 20);
            label6.TabIndex = 44;
            label6.Text = "Tổng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(434, 297);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 43;
            label5.Text = "Giảm giá";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(434, 238);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 42;
            label4.Text = "Số tiền:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(434, 179);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 41;
            label3.Text = "Tên lớp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(434, 120);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 49;
            label2.Text = "Tên học viên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(434, 61);
            label1.Name = "label1";
            label1.Size = new Size(33, 20);
            label1.TabIndex = 40;
            label1.Text = "Mã:";
            // 
            // cbPhuongThuc
            // 
            cbPhuongThuc.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbPhuongThuc.Font = new Font("Segoe UI", 11F);
            cbPhuongThuc.FormattingEnabled = true;
            cbPhuongThuc.Items.AddRange(new object[] { "Cash", "Bank", "Credit", "Momo/Zalo" });
            cbPhuongThuc.Location = new Point(577, 414);
            cbPhuongThuc.Name = "cbPhuongThuc";
            cbPhuongThuc.Size = new Size(215, 28);
            cbPhuongThuc.TabIndex = 60;
            // 
            // ucPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbPhuongThuc);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(tbNote);
            Controls.Add(tbTotal);
            Controls.Add(tbDiscount);
            Controls.Add(tbAmount);
            Controls.Add(tbClassName);
            Controls.Add(tbStudentName);
            Controls.Add(tbPaymentId);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label9);
            Controls.Add(dgvStudentList);
            Controls.Add(tbSearch);
            Name = "ucPayment";
            Size = new Size(1051, 624);
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label9;
        public DataGridView dgvStudentList;
        private TextBox tbSearch;
        private DateTimePicker dtpkEndDate;
        private DateTimePicker dtpkStartDate;
        private Button btnSave;
        private Button btnClear;
        private TextBox tbNote;
        private TextBox tbTotal;
        private TextBox tbDiscount;
        private TextBox tbRoom;
        private TextBox tbAmount;
        private TextBox tbClassName;
        private TextBox tbStudentName;
        private TextBox tbPaymentId;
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
        private ComboBox cbPhuongThuc;
    }
}
