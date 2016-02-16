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

            Program.MainForm.MotorController.PropertyChanged += MotorController_PropertyChanged;
        }

        private void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }

            if (Program.MainForm.MotorController.AtHome || Program.MainForm.MotorController.AtPosition)
            {
                exitButton.Visible = true;
            }
            else
            {
                exitButton.Visible = false;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
