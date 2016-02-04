using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Pages
{
    public partial class SettingsPage : UserControl
    {
        List<UserControl> settingsPageList = new List<UserControl>();

        public SettingsPage()
        {
            InitializeComponent();

            settingsPageList.Add(new Settings.ExitToWindowsPage());
            settingsPageList[0].Dock = DockStyle.Fill;
            settingsPageList[0].Visible = false;
            contentPanel.Controls.Add(settingsPageList[0]);

            categoryListBox.TitleLabel.Title = "Settings";

            categoryListBox.ListBox.SelectedIndexChanged += categoryListBox_SelectedIndexChanged;

            //categoryListBox.ListBox.Items.Add("Folders");
            //categoryListBox.ListBox.Items.Add("Motors");
            //categoryListBox.ListBox.Items.Add("Shaping");
            categoryListBox.ListBox.Items.Add("Exit to Windows");
        }

        private void categoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < settingsPageList.Count; i++)
            {
                if (i == categoryListBox.ListBox.SelectedIndex)
                {
                    settingsPageList[i].Visible = true;
                }
                else
                {
                    settingsPageList[i].Visible = false;
                }
                
            }
        }
    }
}
