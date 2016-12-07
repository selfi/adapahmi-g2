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

        private bool scrollButtonsVisible = true;
        public bool ScrollButtonsVisible
        {
            get
            {
                return scrollButtonsVisible;
            }
            set
            {
                scrollButtonsVisible = value;
                if (value)
                {
                    scrollDownButton.Visible = true;
                    scrollUpButton.Visible = true;
                    touchListBox.Height = this.Height - scrollUpButton.Height;
                }
                else
                {
                    scrollDownButton.Visible = false;
                    scrollUpButton.Visible = false;
                    touchListBox.Height = this.Height;
                }
            }
        }

        private AnchorStyles scrollButtonsAnchor = AnchorStyles.Bottom | AnchorStyles.Left;
        public AnchorStyles ScrollButtonsAnchor
        {
            get
            {
                return scrollButtonsAnchor;
            }
            set
            {
                scrollButtonsAnchor = value;
                scrollUpButton.Anchor = value;
                scrollDownButton.Anchor = value;
            }
        }

        public MenuListBox()
        {
            InitializeComponent();
        }

        private void MenuListBox_SizeChanged(object sender, EventArgs e)
        {
            touchListBox.Width = this.Width;
            if (scrollButtonsVisible)
            {
                touchListBox.Height = this.Height - scrollUpButton.Height;
            }
            else
            {
                touchListBox.Height = this.Height;
            }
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
