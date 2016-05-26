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
using Adapa.Serial;
using Adapa;

namespace AdapaHMI
{
    public partial class InitializationPage : UserControl
    {

        public InitializationPage()
        {
            InitializeComponent();
        }

        private void InitializationPage_Load(object sender, EventArgs e)
        {

            /*
            // Configure buses TODO: Check that COM ports are not the same
            Program.motorBus = new BusMaster(new BusPort(Properties.Settings.Default.MotorBusComPort, (BaudRate)Properties.Settings.Default.MotorBusBaudRate));
            Program.controlBus = new BusMaster(new BusPort(Properties.Settings.Default.ControlBusComPort, (BaudRate)Properties.Settings.Default.ControlBusBaudRate));

            // Movement controller
            Program.movementController = new MovementController(0, Program.motorBus);
            Program.movementController.IssueCommand(MovementController.Command.StoreRegister, BinaryDataConverter.GetBytes(Properties.Settings.Default.MotorCount));

            // Set up motors
            for (int i = 1; i <= Properties.Settings.Default.MotorCount; i++)
            {
                Program.motors[i] = new Motor((ushort)i, Program.motorBus);
            }

            */



        }
    }
}
