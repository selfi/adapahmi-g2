using System;
using System.IO.Ports;
using System.Diagnostics;
using System.Windows.Forms;

namespace AdapaHMI.Motors
{
    /// <summary>
    /// Class for sending commands and receiving replies on the motor bus.
    /// </summary>
    public class MotorBus : IDisposable
    {
        private SerialPort serialPort;
        private Stopwatch busIdleTime;
        private TimeSpan busMinimumIdleTime;

        private int readTimeout;

        private const Byte startupSignalByte = 0xAA;
        private const UInt16 broadCastAddress = 0xFFFF;
        private const int commandPacketSize = 9;
        private const int replyPacketSize = 6;
        private const int frameBitSize = 10;

        /// <summary>
        /// List of available baud rates.
        /// </summary>
        public static readonly int[] BaudRates = { 9600, 14400, 19200, 28800, 38400, 57600, 76800, 115200, 230400, 250000, 500000, 625000, 1250000 };

        /// <summary>
        /// Default constructor.
        /// </summary>
        public MotorBus()
        {
            serialPort = new SerialPort();
            busIdleTime = new Stopwatch();
        }

        /// <summary>
        /// Determines if the MotorBus is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return serialPort.IsOpen;
            }
        }
        
        /// <summary>
        /// Connect to the MotorBus serial port.
        /// </summary>
        /// <param name="portName">Name of the serial port used for the motor bus.</param>
        /// <param name="baudRate">Baud rate to use. Must be a value from BaudRates</param>
        /// <returns></returns>
        public bool Connect(string portName, int baudRate, int readTimeout, int writeTimeout)
        {
            if (Array.IndexOf(BaudRates, baudRate) == -1) return false;
            busMinimumIdleTime = TimeSpan.FromTicks((long)Math.Ceiling(TimeSpan.TicksPerSecond * ((frameBitSize + 1) / (double)baudRate)));
            try
            {
                serialPort.PortName = portName;
                serialPort.BaudRate = baudRate;
                serialPort.Parity = Parity.None;
                serialPort.DataBits = 8;
                serialPort.StopBits = StopBits.One;
                this.readTimeout = readTimeout;
                serialPort.ReadTimeout = this.readTimeout;
                serialPort.WriteTimeout = writeTimeout;
                serialPort.Open();
                if (serialPort.IsOpen)
                {
                    busIdleTime.Restart();
                }
                return serialPort.IsOpen;
            }
            catch
            {
                return false;
            }
        }
        
        /// <summary>
        /// Disconnect from the MotorBus.
        /// </summary>
        public void Disconnect()
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

        /// <summary>
        /// Broadcasts 0xAA to the bus to indicate that the slave device should go into programming mode at startup.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">Thrown when the method is used without the baud rate being 115200.</exception>
        /// <returns>Result of the transmission.</returns>
        public CommandResult BroadcastProgrammingModeStartupSignal()
        {
            if (!serialPort.IsOpen) return CommandResult.NotConnected;
            if (serialPort.BaudRate != 115200) throw new InvalidOperationException();

            while (busIdleTime.Elapsed < busMinimumIdleTime);

            try
            {
                // Write packet to the port
                serialPort.Write(new Byte[] { startupSignalByte }, 0, 1);

                // Wait while packet is being sent
                while (serialPort.BytesToWrite > 0);
            }
            catch
            {
                busIdleTime.Restart();
                return CommandResult.CommunicationTimeout;
            }
            busIdleTime.Restart();
            return CommandResult.CommandSuccessful;
        }
        
        /// <summary>
        /// Broadcasts a command to all motors.
        /// </summary>
        /// <param name="command">Command number.</param>
        /// <param name="parameter">Command parameter.</param>
        /// <param name="value">Command value.</param>
        /// <returns>Result of the transmission.</returns>
        public CommandResult BroadcastCommand(Byte command, Byte parameter = 0, Int32 value = 0)
        {
            if (!serialPort.IsOpen) return CommandResult.NotConnected;

            // Create packet
            Byte[] buffer = new Byte[commandPacketSize];
            unchecked
            {
                buffer[0] = (Byte)(broadCastAddress >> 8);
                buffer[1] = (Byte)broadCastAddress;
                buffer[2] = command;
                buffer[3] = parameter;
                buffer[4] = (Byte)(value >> 24);
                buffer[5] = (Byte)(value >> 16);
                buffer[6] = (Byte)(value >> 8);
                buffer[7] = (Byte)value;
            }
            for (int i = 0; i < commandPacketSize - 1; i++)
            {
                buffer[commandPacketSize - 1] += buffer[i];
            }

            while (busIdleTime.Elapsed < busMinimumIdleTime);

            try
            {
                // Write packet to the port
                serialPort.Write(buffer, 0, commandPacketSize);

                // Wait while packet is being sent
                while (serialPort.BytesToWrite > 0);
                
            }
            catch (TimeoutException)
            {
                busIdleTime.Restart();
                return CommandResult.CommunicationTimeout;
            }
            busIdleTime.Restart();
            return CommandResult.CommandSuccessful;
        }
        
        /// <summary>
        /// Sends command and gets reply. Discards reply value.
        /// </summary>
        /// <param name="address">Communication address of slave device.</param>
        /// <param name="command">Command number.</param>
        /// <param name="value">Command value.</param>
        /// <param name="parameter">Command parameter.</param>
        /// <returns>Result of the communication.</returns>
        public CommandResult SendCommand(UInt16 address, Byte command, Byte parameter = 0, Int32 value = 0)
        {
            Int32 replyValue;
            return SendCommand(address, out replyValue, command, parameter, value);
        }

        /// <summary>
        /// Sends command and gets reply.
        /// </summary
        /// <param name="address">Communication address of slave device.</param>
        /// <param name="replyValue">Reply value from slave device.</param>
        /// <param name="command">Command number.</param>
        /// <param name="parameter">Command parameter.</param>
        /// <param name="value">Command value.</param>
        /// <returns>Result of the communication.</returns>
        public CommandResult SendCommand(UInt16 address, out Int32 replyValue, Byte command, Byte parameter = 0, Int32 value = 0)
        {
            replyValue = -1;

            if (!serialPort.IsOpen) return CommandResult.NotConnected;

            // Create packet
            Byte[] buffer = new Byte[commandPacketSize];
            unchecked
            {
                buffer[0] = (Byte)(address >> 8);
                buffer[1] = (Byte)address;
                buffer[2] = command;
                buffer[3] = parameter;
                buffer[4] = (Byte)(value >> 24);
                buffer[5] = (Byte)(value >> 16);
                buffer[6] = (Byte)(value >> 8);
                buffer[7] = (Byte)value;
            }
            for (int i = 0; i < commandPacketSize - 1; i++)
            {
                buffer[commandPacketSize - 1] += buffer[i];
            }

            if (serialPort.BytesToRead > 0) serialPort.DiscardInBuffer();

            while (busIdleTime.Elapsed < busMinimumIdleTime);

            try
            {
                // Write packet to the port
                serialPort.Write(buffer, 0, commandPacketSize);

                // Wait while packet is being sent
                while (serialPort.BytesToWrite > 0);

                // Read reply
                Stopwatch readTimer = new Stopwatch();
                readTimer.Start();
                while (serialPort.BytesToRead < replyPacketSize)
                {
                    if (readTimer.ElapsedMilliseconds >= readTimeout)
                    {
                        throw new TimeoutException();
                    }
                }
                busIdleTime.Restart();
                serialPort.Read(buffer, 0, replyPacketSize);
            }
            catch
            {
                busIdleTime.Restart();
                //int bytesRead = serialPort.BytesToRead;
                //if (bytesRead > 0)
                //{
                //    serialPort.Read(buffer, 0, serialPort.BytesToRead);
                //}
                //string bufferString = "";
                //for (int i = 0; i < bytesRead; i++)
                //{
                //    bufferString += buffer[i] + " ";
                //}
                //MessageBox.Show(bufferString);
                // Trace.TraceWarning("Communication timeout.");
                return CommandResult.CommunicationTimeout;
            }

            // Checksum of reply
            Byte checksum = 0;
            for (int i = 0; i < replyPacketSize - 1; i++)
            {
                checksum += buffer[i];
            }

            if (checksum != buffer[replyPacketSize - 1])
            {
                //MessageBox.Show(buffer[0].ToString() + " " +
                //    buffer[1].ToString() + " " +
                //    buffer[2].ToString() + " " +
                //    buffer[3].ToString() + " " +
                //    buffer[4].ToString() + " " +
                //    buffer[5].ToString());
                // Trace.TraceWarning("Checksum error.");
                return CommandResult.ChecksumError;
            }

            // Reply value
            replyValue = ((Int32)buffer[1] << 24) | ((Int32)buffer[2] << 16) | ((Int32)buffer[3] << 8) | (Int32)buffer[4];

            return (CommandResult)buffer[0];
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (serialPort != null) serialPort.Dispose();
            }
        }
    }

    /// <summary>
    /// Enum containing possible results from trying to send a command.
    /// </summary>
    public enum CommandResult
    {
        CommandSuccessful = 0,
        InvalidCommand = 1,
        InvalidParameter = 2,
        InvalidValue = 3,
        CommandCurrentlyNotAvailable = 4,
        ChecksumError = 5,
        CommunicationTimeout = 6,
        NotConnected = 7
    }
}