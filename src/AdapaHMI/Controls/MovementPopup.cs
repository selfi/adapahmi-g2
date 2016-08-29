using AdapaHMI.Managers;
using AdapaHMI.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Controls
{
    public enum MovementType
    {
        Calibration,
        Home,
        Shape
    }

    public partial class MovementPopup : Form
    {
        private Form backgroundForm;
        private double progress = 0.0;
        private MovementType movementType;
        private MovementControllerStateManager movementControllerStateManager;
        private ShapeManager shapeManager;

        public static DialogResult Show(MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, MovementType movementType)
        {
            MovementPopup movementPopup = new MovementPopup(movementControllerStateManager, shapeManager, movementType);
            return movementPopup.ShowDialog();
        }

        private MovementPopup(MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, MovementType movementType)
        {
            InitializeComponent();

            this.movementControllerStateManager = movementControllerStateManager;
            this.shapeManager = shapeManager;
            this.movementType = movementType;

            backgroundForm = new Form();
            backgroundForm.FormBorderStyle = FormBorderStyle.None;
            backgroundForm.BackColor = Color.Black;
            backgroundForm.Opacity = 0.5;
            backgroundForm.WindowState = FormWindowState.Maximized;
            backgroundForm.Show();
        }

        private void MovementPopup_Load(object sender, EventArgs e)
        {
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            // TODO: Update
        }

        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MovementControllerStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "MovementState":
                    // TODO
                    break;
                // TODO: Others
            }
        }

        private void progressBarPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(SystemBrushes.Highlight, 0, 0, (float)progress * ((Panel)sender).Width, ((Panel)sender).Height);
        }

        private async void stopButton_Click(object sender, EventArgs e)
        {
            NavigationPage.DisableButton(stopButton);
            try
            {
                await movementControllerStateManager.StopMovementAsync();
            }
            catch (TimeoutException)
            {
                // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
            }
            catch (Exception)
            {
                // Unknown exception
                // TODO: Log
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            NavigationPage.EnableButton(stopButton);
        }

        private void MovementPopup_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void CloseDialog()
        {
            movementControllerStateManager.PropertyChanged -= MovementControllerStateManager_PropertyChanged;
            this.FormClosing -= MovementPopup_FormClosing;
            backgroundForm.Hide();
            this.Close();
        }
    }
}
