using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
// Các hàm dùng cho UI:
namespace EducationApplication.Share
{
    public static class ShareUI
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        public static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );
        // ===== BUTTON =====
        public static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(52, 152, 219);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            btn.Height = 40;
            btn.Cursor = Cursors.Hand;
            btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 20, 20));
        }

        public static void StyleMenuButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(164, 204, 245);
            btn.ForeColor = Color.FromArgb(33, 32, 32);
            btn.Font = new Font("Segoe UI Semibold", 11);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(0, 0, 0, 0);
            btn.Height = 55;
            btn.Cursor = Cursors.Hand;
        }
        public static Button? currentActiveButton = null;

        public static void ActivateButton(Button btn)
        {
            if (currentActiveButton != null)
                currentActiveButton.BackColor = Color.FromArgb(164, 204, 245);

            btn.BackColor = Color.FromArgb(26, 188, 156);
            currentActiveButton = btn;
        }
        public static void btn_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.FromArgb(164, 204, 245);
        }

        public static void btn_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != currentActiveButton)
                btn.BackColor = Color.FromArgb(164, 204, 245);
        }
        
        
        // ===== DATAGRIDVIEW =====
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowTemplate.Height = 32;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // ===== TEXTBOX =====
        public static void StyleTextbox(TextBox tb)
        {
            tb.Font = new Font("Segoe UI", 10);
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tb.Width, tb.Height, 10, 10));
        }

        // ===== COMBOBOX =====
        public static void StyleComboBox(ComboBox cb)
        {
            cb.Font = new Font("Segoe UI", 10);
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, cb.Width, cb.Height, 10, 10));
        }

        // ===== PANEL =====
        public static void ClearPanel(Panel pnl)
        {
            pnl.Controls.Clear();
        }
        public static Region GetRoundedImagePictureBox(PictureBox pictureBox)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, pictureBox.Width, pictureBox.Height);
            Region region = new Region(path);
            return region;
        }
    }
}
