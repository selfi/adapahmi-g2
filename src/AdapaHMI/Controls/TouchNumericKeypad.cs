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
    public partial class TouchNumericKeypad : Form
    {
        private Form backgroundForm;

        public int Value
        {
            get
            {
                return value;
            }
            private set
            {
                this.value = value;
                valueLabel.Text = this.value.ToString();
            }
        }
        private int value;

        public TouchNumericKeypad(int initialValue = 0)
        {
            if (initialValue < 0) throw new ArgumentOutOfRangeException();
            if (GetDigits(initialValue) > 9) throw new ArgumentOutOfRangeException();

            InitializeComponent();

            Value = initialValue;

            backgroundForm = new Form();
            backgroundForm.FormBorderStyle = FormBorderStyle.None;
            backgroundForm.BackColor = Color.Black;
            backgroundForm.Opacity = 0.5;
            backgroundForm.WindowState = FormWindowState.Maximized;
            backgroundForm.Show();
        }

        private int GetDigits(int val)
        {
            return (int)Math.Floor(Math.Log10(val) + 1);
        }

        private void TouchNumericKeypad_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            CloseDialog();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            Value = 0;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            CloseDialog();
        }

        private void CloseDialog()
        {
            this.FormClosing -= TouchNumericKeypad_FormClosing;
            backgroundForm.Hide();
            this.Close();
        }

        private void zeroButton_Click(object sender, EventArgs e)
        {
            UpdateValue(0);
        }
        private void oneButton_Click(object sender, EventArgs e)
        {
            UpdateValue(1);
        }
        private void twoButton_Click(object sender, EventArgs e)
        {
            UpdateValue(2);
        }
        private void threeButton_Click(object sender, EventArgs e)
        {
            UpdateValue(3);
        }
        private void fourButton_Click(object sender, EventArgs e)
        {
            UpdateValue(4);
        }
        private void fiveButton_Click(object sender, EventArgs e)
        {
            UpdateValue(5);
        }
        private void sixButton_Click(object sender, EventArgs e)
        {
            UpdateValue(6);
        }
        private void sevenButton_Click(object sender, EventArgs e)
        {
            UpdateValue(7);
        }
        private void eightButton_Click(object sender, EventArgs e)
        {
            UpdateValue(8);
        }
        private void nineButton_Click(object sender, EventArgs e)
        {
            UpdateValue(9);
        }
        private void UpdateValue(int digit)
        {
            if (Value == 0)
            {
                Value = digit;
            }
            else if (GetDigits(Value) < 9)
            {
                Value = Value * 10 + digit;
            }
        }
    }
}
