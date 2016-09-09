using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Controls
{
    public enum TouchMessageBoxButtons
    {
        OK,
        OKCancel
    }

    public partial class TouchMessageBox : Form
    {
        public static DialogResult Show(string message, TouchMessageBoxButtons buttons = TouchMessageBoxButtons.OK)
        {
            using (TouchMessageBox messageBox = new TouchMessageBox(null, message, buttons))
            {
                return messageBox.ShowDialog();
            }  
        }

        public static DialogResult Show(string title, string message, TouchMessageBoxButtons buttons = TouchMessageBoxButtons.OK)
        {
            using (TouchMessageBox messageBox = new TouchMessageBox(title, message, buttons))
            {
                return messageBox.ShowDialog();
            } 
        }

        private TouchMessageBox(string title, string message, TouchMessageBoxButtons buttons)
        {
            if (message == null) throw new ArgumentNullException();
            if (message.Length == 0) throw new ArgumentException();

            this.Visible = false;

            InitializeComponent();

            textLabel.Text = message;
            this.Height = textLabel.Height + okButton.Height + 24;

            if (title == null || title.Length == 0)
            {
                textLabel.Location = new Point(textLabel.Location.X, textLabel.Location.Y - titleLabel.Height - 12);
                titleLabel.Visible = false;
            }
            else
            {
                titleLabel.Title = title;
                this.Height += titleLabel.Height + 12;
            }
            
            if (buttons == TouchMessageBoxButtons.OK)
            {
                cancelButton.Visible = false;
                okButton.Location = new Point(200, okButton.Location.Y);
            }

            this.TopMost = true;
        }

        private void TouchMessageBox_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void TouchMessageBox_Load(object sender, EventArgs e)
        {
            this.Visible = true;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            CloseDialog();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            CloseDialog();
        }

        private void CloseDialog()
        {
            this.FormClosing -= TouchMessageBox_FormClosing;
            this.Close();
        }
    }
}
