namespace EducationApplication.Presentation.UC
{
    partial class ucTeachers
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
            tabControl1 = new TabControl();
            tabList = new TabPage();
            tabAdd = new TabPage();
            tabDetail = new TabPage();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabList);
            tabControl1.Controls.Add(tabAdd);
            tabControl1.Controls.Add(tabDetail);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 11F);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1173, 582);
            tabControl1.TabIndex = 0;
            // 
            // tabList
            // 
            tabList.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            tabList.Location = new Point(4, 29);
            tabList.Name = "tabList";
            tabList.Padding = new Padding(3);
            tabList.Size = new Size(1165, 549);
            tabList.TabIndex = 0;
            tabList.Text = "Danh sách giáo viên";
            tabList.UseVisualStyleBackColor = true;
            // 
            // tabAdd
            // 
            tabAdd.Location = new Point(4, 29);
            tabAdd.Name = "tabAdd";
            tabAdd.Padding = new Padding(3);
            tabAdd.Size = new Size(1165, 549);
            tabAdd.TabIndex = 2;
            tabAdd.Text = "Thêm mới";
            tabAdd.UseVisualStyleBackColor = true;
            // 
            // tabDetail
            // 
            tabDetail.Location = new Point(4, 29);
            tabDetail.Name = "tabDetail";
            tabDetail.Padding = new Padding(3);
            tabDetail.Size = new Size(1165, 549);
            tabDetail.TabIndex = 3;
            tabDetail.Text = "Chi tiết";
            tabDetail.UseVisualStyleBackColor = true;
            // 
            // ucTeachers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControl1);
            Name = "ucTeachers";
            Size = new Size(1173, 582);
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabList;
        private TabPage tabAdd;
        private TabPage tabDetail;
    }
}
