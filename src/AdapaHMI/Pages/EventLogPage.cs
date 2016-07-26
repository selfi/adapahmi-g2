using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;

namespace AdapaHMI.Pages
{
    public partial class EventLogPage : UserControl
    {

        //public NavigationPage FormParent;

        public EventLogPage()
        {
            InitializeComponent();

            //Trace.Listeners.Add(new TextBoxLogTraceListener(eventLogTextBox, 300));
        }

        /*private void scrollUpButton_Click(object sender, EventArgs e)
        {
            int firstVisibleCharIndex = eventLogTextBox.GetCharIndexFromPosition(new Point(0,0));
            int topLine = eventLogTextBox.GetLineFromCharIndex(firstVisibleCharIndex);

            if ((topLine - 2) > 0)
            {
                eventLogTextBox.SelectionStart = eventLogTextBox.GetFirstCharIndexFromLine(topLine - 2);
            }
            else
            {
                eventLogTextBox.SelectionStart = 0;
            }
            eventLogTextBox.ScrollToCaret();
        }

        private void scrollDownButton_Click(object sender, EventArgs e)
        {
            int lastVisibleCharIndex = eventLogTextBox.GetCharIndexFromPosition(new Point(eventLogTextBox.Width - 1, eventLogTextBox.Height - 1));
            int bottomLine = eventLogTextBox.GetLineFromCharIndex(lastVisibleCharIndex);

            if ((bottomLine + 2) < eventLogTextBox.Lines.Length)
            {
                eventLogTextBox.SelectionStart = eventLogTextBox.GetFirstCharIndexFromLine(bottomLine + 2);
            }
            else
            {
                eventLogTextBox.SelectionStart = eventLogTextBox.GetFirstCharIndexFromLine(eventLogTextBox.Lines.Length - 1);
            }
            eventLogTextBox.ScrollToCaret();
        }

        private void eventLogTextBox_TextChanged(object sender, EventArgs e)
        {
            FormParent.EventLogButton.Image = Properties.Resources.info_highlighted_icon;
        }

        private void EventLogPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                FormParent.EventLogButton.Image = Properties.Resources.info_icon;
            }
        }*/
    }
}
