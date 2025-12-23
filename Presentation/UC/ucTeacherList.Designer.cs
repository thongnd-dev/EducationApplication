namespace EducationApplication.Presentation.UC
{
    partial class ucTeacherList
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
            dgvTeacher = new DataGridView();
            panel1 = new Panel();
            btnAddTeach = new Button();
            btnAdd = new Button();
            tbSearch = new TextBox();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvTeacher).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTeacher
            // 
            dgvTeacher.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTeacher.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTeacher.Dock = DockStyle.Fill;
            dgvTeacher.Location = new Point(0, 0);
            dgvTeacher.Name = "dgvTeacher";
            dgvTeacher.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeacher.Size = new Size(905, 450);
            dgvTeacher.TabIndex = 0;
            dgvTeacher.VirtualMode = true;
            dgvTeacher.CellClick += dgvTeacher_CellClick;
            dgvTeacher.CellContentClick += dgvTeacher_CellContentClick;
            dgvTeacher.DoubleClick += dgvTeacher_DoubleClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAddTeach);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(tbSearch);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(905, 44);
            panel1.TabIndex = 2;
            // 
            // btnAddTeach
            // 
            btnAddTeach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddTeach.BackColor = Color.Aqua;
            btnAddTeach.FlatAppearance.BorderSize = 0;
            btnAddTeach.FlatStyle = FlatStyle.Flat;
            btnAddTeach.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAddTeach.Location = new Point(798, 6);
            btnAddTeach.Name = "btnAddTeach";
            btnAddTeach.Size = new Size(104, 32);
            btnAddTeach.TabIndex = 2;
            btnAddTeach.Text = "Thêm";
            btnAddTeach.UseVisualStyleBackColor = false;
            btnAddTeach.Click += btnAddTeach_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.Aqua;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.Location = new Point(1611, 6);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 32);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // tbSearch
            // 
            tbSearch.Font = new Font("Segoe UI", 11F);
            tbSearch.Location = new Point(8, 9);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderText = "Tìm tên hoặc số điện thoại";
            tbSearch.Size = new Size(537, 27);
            tbSearch.TabIndex = 0;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvTeacher);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 44);
            panel2.Name = "panel2";
            panel2.Size = new Size(905, 450);
            panel2.TabIndex = 3;
            // 
            // ucTeacherList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucTeacherList";
            Size = new Size(905, 494);
            Load += ucTeacherList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTeacher).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public DataGridView dgvTeacher;
        private Panel panel1;
        private Button btnAdd;
        private TextBox tbSearch;
        private Button btnAddTeach;
        private Panel panel2;
    }
}
