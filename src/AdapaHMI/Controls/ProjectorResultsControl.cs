using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Pages
{
    public partial class ProjectorResultsControl : UserControl
    {
        private string projectorID;
        public ProjectorResultsControl(string projectorID)
        {
            InitializeComponent();
            this.projectorID = projectorID;
            this.ProjectorIDLabel.Text = "Projector " + projectorID;
        }

        public void printResults(string results)
        {
            this.resultsTextBox.Text = results;
        }
    }
}
