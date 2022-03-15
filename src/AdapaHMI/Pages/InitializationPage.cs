using System.Windows.Forms;
using System.Drawing;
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

        #region Resize form
        // Resize form: Maximize or Minimize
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
        #endregion Resize form

        #region Drag control
        Point lastPoint;
        private void InitializationPage_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mainForm.Left += e.X - lastPoint.X;
                mainForm.Top += e.Y - lastPoint.Y;
            }
        }

        private void InitializationPage_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
        #endregion Drag control
    }
}
