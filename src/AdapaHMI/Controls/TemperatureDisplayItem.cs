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
    public partial class TemperatureDisplayItem : UserControl
    {
        public Label NameLabel
        {
            get
            {
                return nameLabel;
            }
        }

        public Label TemperatureLabel
        {
            get
            {
                return temperatureLabel;
            }
        }

        public PictureBox TemperatureStatePictureBox
        {
            get
            {
                return temperatureStatePictureBox;
            }
        }

        public TemperatureDisplayItem()
        {
            InitializeComponent();
        }
    }
}
