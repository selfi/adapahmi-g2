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
    public partial class TouchConfirmDialog : Form
    {
        Form backgroundForm;
        MainForm FormParent;

        public TouchConfirmDialog(string title, string text, MainForm FormParent)
        {
            InitializeComponent();

            backgroundForm = new Form();
            backgroundForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            backgroundForm.BackColor = Color.Black;
            backgroundForm.Owner = FormParent;
            backgroundForm.Opacity = 0.5;
            backgroundForm.WindowState = FormWindowState.Maximized;
            backgroundForm.Show();

            titleLabel.Title = title;
            textLabel.Text = text;
            this.Height = textLabel.Height + okButton.Height + titleLabel.Height + 36;
            this.FormParent = FormParent;
        }

        private void ConfirmDialog_FormClosed(object sender, FormClosedEventArgs e)
        {
            backgroundForm.Close();
        }

        private void ConfirmDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

            CloseDialog();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            CloseDialog();
        }

        private void CloseDialog()
        {
            this.FormClosing -= new System.Windows.Forms.FormClosingEventHandler(this.ConfirmDialog_FormClosing);
            FormParent.Activate();
            this.Close();
        }
    }
}
