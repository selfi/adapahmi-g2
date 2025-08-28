using AdapaHMI.Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace AdapaHMI.Controls
{
    public partial class ShapeSettingsBox : Form
    {
        double[] panelPositions;
        double[] positions;
        double[] newPositions;
        double maxScaling;

        public double[] NewPositions
        {
            get
            {
                return newPositions;
            }
        }

        public ShapeSettingsBox(double[] positions, double[] panelPositions, double maxScaling)
        {
            InitializeComponent();

            this.panelPositions = panelPositions;
            this.maxScaling = maxScaling;

            newPositions = positions.Clone() as double[];

            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;

            panelShapingDistanceLabel.Text = panelPositions.Max().ToString("F2", nfi);
            shapingDistancePercentageInputTextBox.Text = "100.0";//(positions.Max()/ panelPositions.Max() * 100).ToString("F2", nfi);
            shapingDistancemmInputTextBox.Text = positions.Max().ToString("F2", nfi);

            this.SetStyle(ControlStyles.ResizeRedraw, true);
            BorderColor = Color.DodgerBlue;
        }

        #region Add form border color property
        private const int hWidth = 12;        // resize handle width
        private const int bWidth = 2;        // border width
        public Color BorderColor { get; set; }

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        protected override void OnPaint(PaintEventArgs e)
        {
            // draw the border..
            using (Pen pen = new Pen(BorderColor, bWidth)
            { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset })
                e.Graphics.DrawRectangle(pen, ClientRectangle);
            // now maybe draw a title text..

            base.OnPaint(e);
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }


        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84) // Trap WM_NCHITTEST
            {
                Point pos = new Point(m.LParam.ToInt32() & 0xffff, m.LParam.ToInt32() >> 16);
                pos = PointToClient(pos);

                bool isTop = pos.Y <= hWidth;
                bool isBottom = pos.Y >= ClientSize.Height - hWidth;
                bool isRight = pos.X >= ClientSize.Width - hWidth;
                bool isLeft = pos.X <= hWidth;

                m.Result = (IntPtr)1;

                if (isTop) m.Result =
                           isLeft ? (IntPtr)13 : isRight ? (IntPtr)14 : (IntPtr)12;
                else if (isBottom) m.Result =
                     isLeft ? (IntPtr)16 : isRight ? (IntPtr)17 : (IntPtr)15;
                else if (isLeft) m.Result = (IntPtr)10;
                else if (isRight) m.Result = (IntPtr)11;

                if (m.Result != (IntPtr)1) return;
            }
            base.WndProc(ref m);
        }

        #endregion Add form border color property

        private void shapingDistancePercentageInputTextBox_Click(object sender, EventArgs e)
        {
            //MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        double percentage = Math.Min((double)numericKeypad.Value/100, maxScaling);
                        double millimeters = panelPositions.Max() * percentage;
                        for (int i = 0; i < panelPositions.Length; i++)
                        {
                            newPositions[i] = panelPositions[i] * percentage;
                        }
                        UpdateValues(percentage * 100, millimeters);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting shaping distance percentage in ShapeSettingsBox:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                //MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }

        private void shapingDistancemmInputTextBox_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        double millimeters = Math.Min(numericKeypad.Value, panelPositions.Max() * maxScaling);
                        double percentage = millimeters/panelPositions.Max();
                        for (int i = 0; i < panelPositions.Length; i++)
                        {
                            newPositions[i] = panelPositions[i] * percentage;
                        }
                        UpdateValues(percentage * 100, millimeters);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting shaping distance percentage in ShapeSettingsBox:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }

        private void acceptButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            CloseDialog();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            CloseDialog();
        }

        private void ShapeSettingsBox_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void UpdateValues(double percentage, double mm)
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;

            shapingDistancemmInputTextBox.Text = mm.ToString("F2",nfi);
            shapingDistancePercentageInputTextBox.Text = percentage.ToString("F2", nfi);
        }

        private void CloseDialog()
        {
            this.FormClosing -= ShapeSettingsBox_FormClosing;
            this.Close();
        }
    }
}
