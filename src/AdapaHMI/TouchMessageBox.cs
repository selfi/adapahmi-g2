using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI
{
    public partial class TouchMessageBox : Form
    {
        Form backgroundForm;

        public TouchMessageBox(string text, bool showOkButton = true)
        {
            InitializeComponent();

            backgroundForm = new Form();
            backgroundForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            backgroundForm.BackColor = Color.Black;
            backgroundForm.Owner = Program.MainForm;
            backgroundForm.Opacity = 0.5;
            backgroundForm.WindowState = FormWindowState.Maximized;
            backgroundForm.Show();
            if (!showOkButton)
            {
                okButton.Visible = false;
            }

            textLabel.Text = text;
            this.Height = textLabel.Height + okButton.Height + 24;
        }

        private void TouchMessageBox_FormClosed(object sender, FormClosedEventArgs e)
        {
            backgroundForm.Close();
        }

        private void TouchMessageBox_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

            CloseDialog();
        }

        public void CloseDialog()
        {
            this.FormClosing -= new System.Windows.Forms.FormClosingEventHandler(this.TouchMessageBox_FormClosing);
            if (Program.MainForm != null)
            {
                Program.MainForm.Activate();
            }
            this.Close();
        }
    }
}
