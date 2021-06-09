using System.Windows.Forms;
using System;

namespace AdapaHMI.Pages
{
    public partial class InitializationPage : UserControl
    {
        private MainForm mainForm;
        public InitializationPage(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;

            this.Dock = DockStyle.Fill;
        }

        public void SetProgressText(string text)
        {
            initializationLabel.Text = text;
        }

        // Resize form: Maximizeor Minimize

        private void InitializationPage_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (mainForm.WindowState == FormWindowState.Normal)
            {
                mainForm.WindowState = FormWindowState.Maximized;
            }
            else
            {
                mainForm.WindowState = FormWindowState.Normal;
            }
        }
    }
}
