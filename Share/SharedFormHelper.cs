using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EducationApplication.Share
{
    public static class SharedFormHelper
    {
        // Load UserControl vào panel chính
        public static void LoadUC(UserControl uc, Panel container)
        {
            container.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            container.Controls.Add(uc);
        }

        // Mở form con dạng dialog
        public static void OpenDialog(System.Windows.Forms.Form frm)
        {
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        // Mở form con bình thường
        public static void OpenForm(System.Windows.Forms.Form frm, System.Windows.Forms.Form parent)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            parent.Hide();
            frm.Show();
        }
    }
}
