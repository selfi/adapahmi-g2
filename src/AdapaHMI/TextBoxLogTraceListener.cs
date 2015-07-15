using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI
{
    class TextBoxLogTraceListener : TraceListener
    {
        TextBox output;

        public TextBoxLogTraceListener(TextBox textBox, int maxTraces = 1)
        {
            output = textBox;
            MaxTraces = maxTraces;
        }

        private int traceCount = 0;

        private int maxTraces = 1;
        public int MaxTraces
        {
            get
            {
                return maxTraces;
            }
            set
            {
                maxTraces = Math.Max(1, value);
            }
        }
        
        public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
        {
            if (output.InvokeRequired)
            {
                output.BeginInvoke((Action)(() => TraceEvent(eventCache, source, eventType, id, message)));
                return;
            }

            if (traceCount == 0)
            {
                output.Text = "[" + DateTime.Now.ToString("dd/MM/yy HH:mm:ss") + "] " + eventType.ToString() + ": " + message;
            }
            else
            {
                output.Text = "[" + DateTime.Now.ToString("dd/MM/yy HH:mm:ss") + "] " + eventType.ToString() + ": " + message + Environment.NewLine + output.Text;
            }
            traceCount++;
            while (traceCount > MaxTraces)
            {
                int lastNewLineIndex = output.Text.LastIndexOf(Environment.NewLine);
                output.Text = output.Text.Substring(0, lastNewLineIndex);
                traceCount--;
            }
        }

        public override void Write(string message)
        {
        }

        public override void WriteLine(string message)
        {
        }
    }
}
