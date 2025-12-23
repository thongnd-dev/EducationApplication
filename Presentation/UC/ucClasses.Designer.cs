namespace EducationApplication.Presentation.UC
{
    partial class ucClasses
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
            btnAddClasses = new Button();
            tbSearch = new TextBox();
            dgvClasses = new DataGridView();
            label9 = new Label();
            dgvStudentDetail = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClasses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudentDetail).BeginInit();
            SuspendLayout();
            // 
            // btnAddClasses
            // 
            btnAddClasses.BackColor = Color.Aqua;
            btnAddClasses.FlatAppearance.BorderSize = 0;
            btnAddClasses.FlatStyle = FlatStyle.Flat;
            btnAddClasses.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAddClasses.Location = new Point(312, 13);
            btnAddClasses.Name = "btnAddClasses";
            btnAddClasses.Size = new Size(104, 32);
            btnAddClasses.TabIndex = 4;
            btnAddClasses.Text = "Thêm";
            btnAddClasses.UseVisualStyleBackColor = false;
            btnAddClasses.Click += btnAddClasses_Click;
            // 
            // tbSearch
            // 
            tbSearch.Font = new Font("Segoe UI", 11F);
            tbSearch.Location = new Point(3, 16);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderText = "Tìm tên lớp";
            tbSearch.Size = new Size(289, 27);
            tbSearch.TabIndex = 3;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // dgvClasses
            // 
            dgvClasses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClasses.Location = new Point(3, 52);
            dgvClasses.Name = "dgvClasses";
            dgvClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClasses.Size = new Size(413, 527);
            dgvClasses.TabIndex = 5;
            dgvClasses.VirtualMode = true;
            dgvClasses.CellClick += dgvClasses_CellClick;
            dgvClasses.CellContentClick += dgvClasses_CellContentClick;
            dgvClasses.DoubleClick += dgvClasses_DoubleClick;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.BackColor = Color.FromArgb(188, 236, 250);
            label9.BorderStyle = BorderStyle.FixedSingle;
            label9.FlatStyle = FlatStyle.Flat;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label9.Location = new Point(434, 16);
            label9.Name = "label9";
            label9.Size = new Size(553, 26);
            label9.TabIndex = 6;
            label9.Text = "Danh sách học viên";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvStudentDetail
            // 
            dgvStudentDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudentDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentDetail.Location = new Point(434, 52);
            dgvStudentDetail.Name = "dgvStudentDetail";
            dgvStudentDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudentDetail.Size = new Size(553, 527);
            dgvStudentDetail.TabIndex = 7;
            dgvStudentDetail.VirtualMode = true;
            // 
            // ucClasses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvStudentDetail);
            Controls.Add(label9);
            Controls.Add(dgvClasses);
            Controls.Add(btnAddClasses);
            Controls.Add(tbSearch);
            Name = "ucClasses";
            Size = new Size(990, 582);
            Load += ucClasses_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClasses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudentDetail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddClasses;
        private TextBox tbSearch;
        public DataGridView dgvClasses;
        private Label label9;
        public DataGridView dgvStudentDetail;
    }
}
