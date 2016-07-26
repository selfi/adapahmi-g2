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
    public partial class OptionsPage : UserControl
    {
        /*List<UserControl> optionsPagelist = new List<UserControl>();*/

        public OptionsPage()
        {
            InitializeComponent();

            /*optionsPagelist.Add(new Options.ExitToWindowsPage());
            optionsPagelist[0].Dock = DockStyle.Fill;
            optionsPagelist[0].Visible = false;
            contentPanel.Controls.Add(optionsPagelist[0]);

            categoryListBox.TitleLabel.Title = "Options";

            categoryListBox.ListBox.SelectedIndexChanged += categoryListBox_SelectedIndexChanged;

            //categoryListBox.ListBox.Items.Add("Folders");
            //categoryListBox.ListBox.Items.Add("Motors");
            //categoryListBox.ListBox.Items.Add("Shaping");
            categoryListBox.ListBox.Items.Add("Exit to Windows");*/
        }

        /*private void categoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < optionsPagelist.Count; i++)
            {
                if (i == categoryListBox.ListBox.SelectedIndex)
                {
                    optionsPagelist[i].Visible = true;
                }
                else
                {
                    optionsPagelist[i].Visible = false;
                }
                
            }
        }*/
    }
}
