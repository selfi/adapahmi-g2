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
    public partial class TitleLabel : UserControl
    {
        public string Title
        {
            get
            {
                return title.Text;
            }
            set
            {
                title.Text = value;
            }
        }

        public TitleLabel()
        {
            InitializeComponent();
        }

        private void TitleLabel_SizeChanged(object sender, EventArgs e)
        {
            titleRule.Width = this.Width;
        }
    }
}
