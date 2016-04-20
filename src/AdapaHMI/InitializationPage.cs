using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI
{
    public partial class InitializationPage : UserControl
    {
        bool initalizationSuccesful = false;

        public InitializationPage()
        {
            InitializeComponent();
        }

        public bool initializationFinished ()
        {
            return initalizationSuccesful;
        }

        private void InitializationPage_Load(object sender, EventArgs e)
        {
            //Run initialization
        }
    }
}
