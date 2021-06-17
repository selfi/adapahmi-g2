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
using System.Globalization;
using System.Threading;
using System.Diagnostics;

using Adapa;
using Adapa.Mould;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    public partial class SystemStatusPage : UserControl
    {
        List<UserControl> systemStatusPages = new List<UserControl>();

        public SystemStatusPage(MovementControllerStateManager movementControllerStateManager,
            MotorsStateManager motorsStateManager,
            LaserProjectorStateManager laserProjectorStateManager,
            TemperatureStateManager temperatureStateManager,
            MouldStateManager mouldStateManager,
            ShapeManager shapeManager,
            EndStopPositionsManager endStopPositionsManager)
        {
            InitializeComponent();

            systemStatusPages.Add(new SystemStatus.GeneralPage(movementControllerStateManager,
                motorsStateManager,
                laserProjectorStateManager,
                temperatureStateManager,
                mouldStateManager,
                shapeManager,
                endStopPositionsManager));
            systemStatusPages.Add(new SystemStatus.MotorsPage(motorsStateManager,
                movementControllerStateManager,
                shapeManager,
                endStopPositionsManager,
                temperatureStateManager));
            if (laserProjectorStateManager != null)
            {
                systemStatusPages.Add(new SystemStatus.LaserProjectorPage(laserProjectorStateManager));
            }
            if (temperatureStateManager != null)
            {
                systemStatusPages.Add(new SystemStatus.TemperaturePage(temperatureStateManager));
            }
            for (int i = 0; i < systemStatusPages.Count; i++)
            {
                systemStatusPages[i].Dock = DockStyle.Fill;
                systemStatusPages[i].Visible = false;
                contentPanel.Controls.Add(systemStatusPages[i]);
            }

            categoryListBox.ListBox.SelectedIndexChanged += categoryListBox_SelectedIndexChanged;
            categoryListBox.ListBox.Items.Add("General");
            categoryListBox.ListBox.Items.Add("Motors");
            if (laserProjectorStateManager != null)
            {
                if (NavigationPage.CurrentScreenWidth == 800 && NavigationPage.CurrentScreenHeight == 600)
                    categoryListBox.ListBox.Items.Add("Laser" + Environment.NewLine + "Projector");
                else
                    categoryListBox.ListBox.Items.Add("Laser Projector");
            }
            if (temperatureStateManager != null)
            {
                categoryListBox.ListBox.Items.Add("Temperature");
            }

            categoryListBox.ListBox.SelectedIndex = 0;

            if (NavigationPage.CurrentScreenWidth == 800 && NavigationPage.CurrentScreenHeight == 600)
            {
                categoryListBox.Width = (int)((1.0 / 6.0) * contentPanel.Width);
                categoryListBox.Dock = DockStyle.Left;
                contentPanel.Dock = DockStyle.Right;
            }
        }

        private void categoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (categoryListBox.ListBox.SelectedIndex >= 0 && categoryListBox.ListBox.SelectedIndex < systemStatusPages.Count)
            {
                systemStatusPages[categoryListBox.ListBox.SelectedIndex].Visible = true;
            }
            for (int i = 0; i < systemStatusPages.Count; i++)
            {
                if (i != categoryListBox.ListBox.SelectedIndex)
                {
                    systemStatusPages[i].Visible = false;
                }
            }
        }

        public static Color GetStateColor(SystemState state)
        {
            switch (state)
            {
                case SystemState.OK:
                    return Color.FromArgb(122, 201, 67);
                case SystemState.Warning:
                    return Color.Gold;
                case SystemState.Error:
                    return Color.Red;
                case SystemState.Unknown:
                    return Color.Black;
                default:
                    return Color.Black;
            }
        }

        public static Image GetStateImage(SystemState state)
        {
            switch (state)
            {
                case SystemState.OK:
                    return Properties.Resources.green_check_mark_icon;
                case SystemState.Warning:
                    return Properties.Resources.yellow_exclamation_mark_icon;
                case SystemState.Error:
                    return Properties.Resources.red_cross_icon;
                case SystemState.Unknown:
                    return Properties.Resources.question_mark_icon;
                default:
                    return Properties.Resources.question_mark_icon;
            }
        }
    }
}
