using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Motors
{
    // TODO: Write TimeoutException into comments
    public class ProgrammableNode
    {
        private UInt16 address;
        public UInt16 Address
        {
            get
            {
                return address;
            }
            protected set
            {
                address = value;
            }
        }

        private static int communicationAttempts = 5;
        public static int CommunicationAttempts
        {
            get
            {
                return communicationAttempts;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException();
                }
                communicationAttempts = value;
            }
        }

        #region Enums

        public enum Command
        {
            Reset = 128,
            EnterProgrammingMode = 129,
            ExitProgrammingMode = 130,
            SetMemoryAddress = 131,
            EraseApplicationPage = 132,
            FillApplicationPage = 133,
            WriteApplicationPage = 134,
            ReadApplicationDWord = 135,
            WriteEEPROMByte = 136,
            ReadEEPROMByte = 137
        }

        public enum MemorySection
        {
            Application,
            EEPROM
        }
        public enum AddressIncrement
        {
            PostIncrement,
            NoPostIncrement
        }

        #endregion

        public ProgrammableNode(UInt16 address)
        {
            Debug.Assert(address != 0xFFFF);
            Address = address;
        }

        #region Commands

        /// <summary>
        /// Reset the motor. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult Reset(MotorBus bus)
        {
            return SendCommandRepeated(bus, (Byte)Command.Reset);
        }

        /// <summary>
        /// <para>Enter the programming mode of the motor. Command is attempted CommunicationAttempts times.</para>
        /// <para>Note:</para>
        /// <para>The command might be successful while returning InvalidCommand instead
        /// of CommandSuccessful. This will happen if a reply is not received in an attempt, but the 
        /// motor received the command.</para>
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult EnterProgrammingMode(MotorBus bus)
        {
            return SendCommandRepeated(bus, (Byte)Command.EnterProgrammingMode);
        }

        /// <summary>
        /// <para>Exit the programming mode of the motor. Command is attempted CommunicationAttempts times.</para>
        /// <para>Note:</para>
        /// <para>The command might be successful while returning InvalidCommand instead
        /// of CommandSuccessful. This will happen if a reply is not received in an attempt, but the 
        /// motor received the command.</para>
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult ExitProgrammingMode(MotorBus bus)
        {
            return SendCommandRepeated(bus, (Byte)Command.ExitProgrammingMode);
        }

        /// <summary>
        /// Set the memory address of the selected section. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="memorySection">Memory section to set address for.</param>
        /// <param name="address">Memory address to set.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult SetMemoryAddress(MotorBus bus, MemorySection memorySection, UInt16 address)
        {
            return SendCommandRepeated(bus, (Byte)Command.SetMemoryAddress, (Byte)memorySection, address);
        }

        /// <summary>
        /// Erase application page. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="address">Memory address that belongs to the page.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult EraseApplicationPage(MotorBus bus, UInt16 address)
        {
            return SendCommandRepeated(bus, (Byte)Command.EraseApplicationPage, 0, address);
        }

        /// <summary>
        /// Fill application page. Command is attempted only once.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="addressIncrement">Increment of memory address after operation.</param>
        /// <param name="data">Data to fill page with.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult FillApplicationPage(MotorBus bus, AddressIncrement addressIncrement, UInt32 data)
        {
            CommandResult result = bus.SendCommand(Address, (Byte)Command.FillApplicationPage, (Byte)addressIncrement, (Int32)data);
            if (result == CommandResult.ChecksumError || result == CommandResult.CommunicationTimeout)
            {
                throw new TimeoutException();
            }
            return result;
        }

        /// <summary>
        /// Write application page. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="address">Memory address that belongs to the page.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult WriteApplicationPage(MotorBus bus, UInt16 address)
        {
            return SendCommandRepeated(bus, (Byte)Command.WriteApplicationPage, 0, address);
        }

        /// <summary>
        /// Read application double word (UInt32). Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="address">Memory address to read from.</param>
        /// <param name="data">Read data.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult ReadApplicationDWord(MotorBus bus, UInt16 address, out UInt32 data)
        {
            Int32 replyValue;
            CommandResult result = SendCommandRepeated(bus, out replyValue, (Byte)Command.ReadApplicationDWord, 0, address);
            data = (UInt32)replyValue;
            return result;
        }

        /// <summary>
        /// Write EEPROM byte. Command is attempted only once.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="addressIncrement">Increment of memory address after operation.</param>
        /// <param name="data">Data to write.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult WriteEEPROMByte(MotorBus bus, AddressIncrement addressIncrement, Byte data)
        {
            CommandResult result = bus.SendCommand(Address, (Byte)Command.WriteEEPROMByte, (Byte)addressIncrement, data);
            if (result == CommandResult.ChecksumError || result == CommandResult.CommunicationTimeout)
            {
                throw new TimeoutException();
            }
            return result;
        }

        /// <summary>
        /// Read EEPROM byte. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="address">Memory address to read from.</param>
        /// <param name="data">Read data.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult ReadEEPROMByte(MotorBus bus, UInt16 address, out Byte data)
        {
            Int32 replyValue;
            CommandResult result = SendCommandRepeated(bus, out replyValue, (Byte)Command.ReadEEPROMByte, 0, address);
            data = (Byte)replyValue;
            return result;
        }

        #endregion

        protected CommandResult SendCommandRepeated(MotorBus bus, Byte command, Byte parameter = 0, Int32 value = 0)
        {
            Int32 replyValue;
            return SendCommandRepeated(bus, out replyValue, command, parameter, value);
        }
        protected CommandResult SendCommandRepeated(MotorBus bus, out Int32 replyValue, Byte command, Byte parameter = 0, Int32 value = 0)
        {
            replyValue = 0;
            CommandResult result = CommandResult.CommandSuccessful;

            for (int i = 0; i < communicationAttempts; i++)
            {
                result = bus.SendCommand(Address, out replyValue, command, parameter, value);
                if (result != CommandResult.ChecksumError && result != CommandResult.CommunicationTimeout)
                {
                    return result;
                }
                //Trace.TraceWarning("Communication attempt " + (i+1).ToString() + " with node " + Address + " failed with " + result.ToString() + "."); // TEMP
            }
            throw new TimeoutException();
        }
    }
}
