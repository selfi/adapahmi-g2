using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Runtime.InteropServices;

using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    public partial class NavigationPage : UserControl
    {
        private ProjectsPage projectsPage;
        private LaserProjectorPage laserProjectorPage = null;
        private SystemStatusPage systemStatusPage;

        private PowerPage powerPage;

        private ProjectsManager projectsManager;
        private ShapeManager shapeManager;
        private EndStopPositionsManager endStopPositionsManager;
        private SequenceManager sequenceManager;

        private MovementControllerStateManager movementControllerStateManager;
        private MotorsStateManager motorsStateManager;
        private LaserProjectorStateManager laserProjectorStateManager;
        private TemperatureStateManager temperatureStateManager;
        private MouldStateManager mouldStateManager;

        private MainForm mainForm;

        public static int CurrentScreenWidth = Screen.PrimaryScreen.Bounds.Width;
        public static int CurrentScreenHeight = Screen.PrimaryScreen.Bounds.Height;

        private Button currentSelectedButton;

        public static void DisableButton(Button button)
        {
            button.FlatAppearance.BorderColor = Color.Silver;
            button.Enabled = false;
        }

        public static void EnableButton(Button button)
        {
            button.FlatAppearance.BorderColor = button.ForeColor;
            button.Enabled = true;
        }

        public NavigationPage(ProjectsManager projectsManager, 
            ShapeManager shapeManager,
            MovementControllerStateManager movementControllerStateManager, 
            MotorsStateManager motorsStateManager, 
            LaserProjectorStateManager laserProjectorStateManager, 
            TemperatureStateManager temperatureStateManager, 
            MouldStateManager mouldStateManager,
            EndStopPositionsManager endStopPositionsManager,
            SequenceManager sequenceManager,
            MainForm mainForm)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.shapeManager = shapeManager;
            this.movementControllerStateManager = movementControllerStateManager;
            this.motorsStateManager = motorsStateManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.mouldStateManager = mouldStateManager;
            this.endStopPositionsManager = endStopPositionsManager;
            this.mainForm = mainForm;
            this.sequenceManager = sequenceManager;

            this.Dock = DockStyle.Fill;

            currentSelectedButton = projectsButton;

            if (laserProjectorStateManager == null)
            {
                laserProjectorButton.Visible = false;
                systemStatusButton.Location = new Point(systemStatusButton.Location.X - laserProjectorButton.Width, systemStatusButton.Location.Y);
            }

            if (CurrentScreenWidth == 800 && CurrentScreenHeight == 600)
            {
                maximizeOrMinimizeButton.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
                powerButton.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
                maximizeOrMinimizeButton.Visible = false;
            }
            
            // this is to avoid visual artifacts
            int style = NativeWinAPI.GetWindowLong(this.Handle, NativeWinAPI.GWL_EXSTYLE);
            style |= NativeWinAPI.WS_EX_COMPOSITED;
            NativeWinAPI.SetWindowLong(this.Handle, NativeWinAPI.GWL_EXSTYLE, style);
        }

        private void projectsButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(projectsButton);
            // Make projectsPage visible
            setVisiblePage(projectsPage);
            currentSelectedButton = projectsButton;
        }
        private void laserProjectorButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(laserProjectorButton);
            // Make laserProjectorPage visible
            setVisiblePage(laserProjectorPage);
            currentSelectedButton = laserProjectorButton;
        }
        private void systemStatusButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(systemStatusButton);
            // Make systemStatusPage visible
            setVisiblePage(systemStatusPage);
            currentSelectedButton = systemStatusButton;
        }

        private void powerButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(powerButton);
            // Make powerPage visible
            setVisiblePage(powerPage);
            currentSelectedButton = powerButton;
        }

        private void setVisiblePage(UserControl page)
        {
            projectsPage.Visible = page is ProjectsPage;
            if (laserProjectorPage != null) laserProjectorPage.Visible = page is LaserProjectorPage;
            systemStatusPage.Visible = page is SystemStatusPage;

            powerPage.Visible = page is PowerPage;
        }

        private void UpdateSelectedPageIndicator(Button selectedPageButton)
        {
            selectedPageIndicatorLabel.Width = selectedPageButton.Width;
            selectedPageIndicatorLabel.Location = new Point(selectedPageButton.Location.X, selectedPageIndicatorLabel.Location.Y);
        }

        private void NavigationPage_Load(object sender, EventArgs e)
        {
            // Add Projects page
            projectsPage = new ProjectsPage(projectsManager, shapeManager, laserProjectorStateManager, motorsStateManager, temperatureStateManager, movementControllerStateManager, sequenceManager);
            projectsPage.Dock = DockStyle.Fill;
            projectsPage.Visible = true;
            pagePanel.Controls.Add(projectsPage);

            if (laserProjectorStateManager != null)
            {
                // Add LaserProjector page
                laserProjectorPage = new LaserProjectorPage(laserProjectorStateManager);
                laserProjectorPage.Dock = DockStyle.Fill;
                laserProjectorPage.Visible = false;
                pagePanel.Controls.Add(laserProjectorPage);
            }

            // Add SystemStatus page
            systemStatusPage = new SystemStatusPage(movementControllerStateManager, motorsStateManager, laserProjectorStateManager, temperatureStateManager, mouldStateManager, shapeManager, endStopPositionsManager);
            systemStatusPage.Dock = DockStyle.Fill;
            systemStatusPage.Visible = false;
            pagePanel.Controls.Add(systemStatusPage);

            // Add Power page
            powerPage = new PowerPage(movementControllerStateManager, shapeManager, motorsStateManager, temperatureStateManager, mainForm);
            powerPage.Dock = DockStyle.Fill;
            powerPage.Visible = false;
            pagePanel.Controls.Add(powerPage);

            mouldStateManager.PropertyChanged += MouldStateManager_PropertyChanged;
            UpdateSystemStatus();
        }

        private void MouldStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MouldStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateSystemStatus();
                    break;
            }
        }

        private void UpdateSystemStatus()
        {
            systemStatusButton.Image = SystemStatusPage.GetStateImage(mouldStateManager.State);
        }

        // Minimize or maximize form
        private void maximizeOrMinimizeButton_Click(object sender, EventArgs e)
        {
            if (mainForm.WindowState == FormWindowState.Normal)
            {
                mainForm.WindowState = FormWindowState.Maximized;
                maximizeOrMinimizeButton.Image = Properties.Resources.minimize_window_icon;
                maximizeOrMinimizeButton.Text = "Minimize";
                UpdateSelectedPageIndicator(currentSelectedButton);
            }
            else
            {
                mainForm.WindowState = FormWindowState.Normal;
                maximizeOrMinimizeButton.Image = Properties.Resources.maximize_page_icon;
                maximizeOrMinimizeButton.Text = "Maximize";
                UpdateSelectedPageIndicator(currentSelectedButton);
            }
        }

        // Minimize or maximize the form when double clicking (an alternative to the minimizeOrMaximize button)
        private void titleBar_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (CurrentScreenWidth != 800 && CurrentScreenHeight != 600)
            {
                if (mainForm.WindowState == FormWindowState.Normal)
                {
                    mainForm.WindowState = FormWindowState.Maximized;
                    maximizeOrMinimizeButton.Image = Properties.Resources.minimize_window_icon;
                    maximizeOrMinimizeButton.Text = "Minimize";
                }
                else
                {
                    mainForm.WindowState = FormWindowState.Normal;
                    maximizeOrMinimizeButton.Image = Properties.Resources.maximize_page_icon;
                    maximizeOrMinimizeButton.Text = "Maximize";
                }
            }
        }

        #region Drag control
        Point lastPoint;
        private void titleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mainForm.Left += e.X - lastPoint.X;
                mainForm.Top += e.Y - lastPoint.Y;
            }
        }

        private void titleBar_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
        #endregion Drag control

        #region Resize form
        
        private int tolerance = 16;
        private Rectangle sizeGripRectangle;

        // Exclude bottom right region of user control and panel in order to be able to resize the main form
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            var region = new Region(new Rectangle(0, 0, this.ClientRectangle.Width, this.ClientRectangle.Height));
            sizeGripRectangle = new Rectangle(this.ClientRectangle.Width - tolerance, this.ClientRectangle.Height - tolerance, tolerance, tolerance);
            region.Exclude(sizeGripRectangle);
            this.pagePanel.Region = region;
            this.Region = region;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            ControlPaint.DrawSizeGrip(e.Graphics, Color.Transparent, sizeGripRectangle);
        }
        #endregion Resize form

        #region Avoid flickering
        internal static class NativeWinAPI
        {
            internal static readonly int GWL_EXSTYLE = -20;
            internal static readonly int WS_EX_COMPOSITED = 0x02000000;

            [DllImport("user32")]
            internal static extern int GetWindowLong(IntPtr hWnd, int nIndex);

            [DllImport("user32")]
            internal static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        }
        #endregion Avoid flickering

        /// <summary>
        /// Update the button indicator location to be under the selected button at all times, also when resizing the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NavigationPage_SizeChanged(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(currentSelectedButton);
        }
    }
}
