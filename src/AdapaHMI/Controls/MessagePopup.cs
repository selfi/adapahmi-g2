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
    public partial class MessagePopup : Form
    {
        Form backgroundForm;

        public MessagePopup(string message) : this(null, message)
        {
        }
        public MessagePopup(string title, string message)
        {
            if (message == null) throw new ArgumentNullException();
            if (message.Length == 0) throw new ArgumentException();

            InitializeComponent();

            textLabel.Text = message;
            this.Height = textLabel.Height + 24;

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

            backgroundForm = new Form();
            backgroundForm.FormBorderStyle = FormBorderStyle.None;
            backgroundForm.BackColor = Color.Black;
            backgroundForm.Opacity = 0.5;
            backgroundForm.WindowState = FormWindowState.Maximized;
            backgroundForm.TopMost = true;
            backgroundForm.Show();

            this.TopMost = true;
        }

        private void MessagePopup_FormClosed(object sender, FormClosedEventArgs e)
        {
            backgroundForm.Hide();
            backgroundForm.Close();
        }
    }
}
