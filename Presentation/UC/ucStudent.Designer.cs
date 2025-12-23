namespace EducationApplication.Presentation.UC
{
    partial class ucStudent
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
            panel1 = new Panel();
            tabControl1 = new TabControl();
            tabList = new TabPage();
            tabAdd = new TabPage();
            tabDetail = new TabPage();
            tabAttendance = new TabPage();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(tabControl1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(3);
            panel1.Size = new Size(1023, 544);
            panel1.TabIndex = 1;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabList);
            tabControl1.Controls.Add(tabAdd);
            tabControl1.Controls.Add(tabDetail);
            tabControl1.Controls.Add(tabAttendance);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 11F);
            tabControl1.Location = new Point(3, 3);
            tabControl1.Margin = new Padding(6);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1017, 538);
            tabControl1.TabIndex = 0;
            // 
            // tabList
            // 
            tabList.Location = new Point(4, 29);
            tabList.Name = "tabList";
            tabList.Padding = new Padding(3);
            tabList.Size = new Size(1009, 505);
            tabList.TabIndex = 0;
            tabList.Text = "Danh sách học sinh";
            tabList.UseVisualStyleBackColor = true;
            // 
            // tabAdd
            // 
            tabAdd.Location = new Point(4, 29);
            tabAdd.Name = "tabAdd";
            tabAdd.Padding = new Padding(3);
            tabAdd.Size = new Size(1009, 505);
            tabAdd.TabIndex = 1;
            tabAdd.Text = "Tiếp nhận học sinh";
            tabAdd.UseVisualStyleBackColor = true;
            // 
            // tabDetail
            // 
            tabDetail.Location = new Point(4, 29);
            tabDetail.Name = "tabDetail";
            tabDetail.Padding = new Padding(3);
            tabDetail.Size = new Size(1009, 505);
            tabDetail.TabIndex = 2;
            tabDetail.Text = "Chi tiết học sinh";
            tabDetail.UseVisualStyleBackColor = true;
            // 
            // tabAttendance
            // 
            tabAttendance.Location = new Point(4, 29);
            tabAttendance.Name = "tabAttendance";
            tabAttendance.Padding = new Padding(3);
            tabAttendance.Size = new Size(1009, 505);
            tabAttendance.TabIndex = 5;
            tabAttendance.Text = "Chuyên cần";
            tabAttendance.UseVisualStyleBackColor = true;
            // 
            // ucStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ucStudent";
            Size = new Size(1023, 544);
            panel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabList;
        private TabPage tabAdd;
        private TabPage tabDetail;
        private TabPage tabAttendance;
        
    }
}
