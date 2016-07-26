using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Controls
{
    public partial class MenuListBox : UserControl
    {
        public TitleLabel TitleLabel
        {
            get
            {
                return titleLabel;
            }
        }

        public ListBox ListBox
        {
            get
            {
                return touchListBox;
            }
        }

        public Button ScrollUpButton
        {
            get
            {
                return scrollUpButton;
            }
        }

        public Button ScrollDownButton
        {
            get
            {
                return scrollDownButton;
            }
        }

        public MenuListBox()
        {
            InitializeComponent();
        }

        private void MenuListBox_SizeChanged(object sender, EventArgs e)
        {
            titleLabel.Width = this.Width;
            touchListBox.Width = this.Width;
            touchListBox.Height = this.Height - scrollUpButton.Height - touchListBox.Location.Y;
        }

        private void scrollUpButton_Click(object sender, EventArgs e)
        {
            touchListBox.TopIndex--;
            touchListBox.TopIndex--;
            touchListBox.TopIndex--;
        }

        private void scrollDownButton_Click(object sender, EventArgs e)
        {
            touchListBox.TopIndex++;
            touchListBox.TopIndex++;
            touchListBox.TopIndex++;
        }
    }
}
