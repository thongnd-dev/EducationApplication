using EducationApplication.App;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Reset Control, lock/unlock controls
namespace EducationApplication.Share
{
    public static class ShareControl
    {
        public static void ResetInputs(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox tb) tb.Text = "";
                if (c is ComboBox cb) cb.SelectedIndex = -1;
                if (c is DateTimePicker dt) dt.Value = DateTime.Now;
            }
        }

        public static void SetEnableInputs(Control container, bool enable)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox || c is ComboBox || c is DateTimePicker)
                    c.Enabled = enable;
            }
        }
    }
}
