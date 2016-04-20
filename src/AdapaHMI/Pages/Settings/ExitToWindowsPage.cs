using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Pages.Settings
{
    public partial class ExitToWindowsPage : UserControl
    {
        public ExitToWindowsPage()
        {
            InitializeComponent();
        }

        private void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }
               exitButton.Visible = true;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
