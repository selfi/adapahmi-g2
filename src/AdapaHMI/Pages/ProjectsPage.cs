using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace AdapaHMI.Pages
{
    public partial class ProjectsPage : UserControl
    {
        Projects.PanelSelectPage panelSelectPage;
        Projects.PanelPage panelPage;

        public ProjectsPage()
        {
            InitializeComponent();
        }

        private void ProjectsPage_Load(object sender, EventArgs e)
        {
            panelSelectPage = new Projects.PanelSelectPage();
            panelSelectPage.Dock = DockStyle.Fill;
            panelSelectPage.Visible = true;
            panelSelectPage.PropertyChanged += panelSelectPage_PropertyChanged;
            contentPanel.Controls.Add(panelSelectPage);

            panelPage = new Projects.PanelPage();
            panelPage.Dock = DockStyle.Fill;
            panelPage.Visible = false;
            contentPanel.Controls.Add(panelPage);
        }

        void panelSelectPage_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "SelectedPanel")
            {
                if (panelSelectPage.SelectedPanel != "")
                {
                    panelPage.Visible = true;
                    panelSelectPage.Visible = false;
                }
                else
                {
                    panelSelectPage.Visible = true;
                    panelPage.Visible = false;
                }
            }
        }
    }
}
