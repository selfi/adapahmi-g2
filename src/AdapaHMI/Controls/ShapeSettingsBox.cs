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

            panelShapingDistanceLabel.Text = panelPositions.Max().ToString();
            shapingDistancePercentageInputTextBox.Text = (positions.Max()/ panelPositions.Max() * 100).ToString();
            shapingDistancemmInputTextBox.Text = positions.Max().ToString();
        }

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
