using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Motors
{
    // TODO: Write TimeoutException into comments
    public sealed class MovementController : ProgrammableNode
    {
        #region Enums

        new public enum Command
        {
            Start = 0,
            Stop = 1,
            WriteRegister = 2,
            ReadRegister = 3,
            StoreRegister = 4,

            Reset = 128,
            EnterProgrammingMode = 129,
            ExitProgrammingMode = 130,
            SetAddress = 131,
            EraseApplicationPage = 132,
            FillApplicationPage = 133,
            WriteApplicationPage = 134,
            ReadApplicationDWord = 135,
            WriteEEPROMByte = 136,
            ReadEEPROMByte = 137
        }
        public enum Register
        {
            Status = 0,
            Warnings,
            SafetyStopEngaged,

            AtPositionWindow = 64,
            PositioningAttempts,
            StopOnStall,

            Address = 192,
            BaudRate,
            MotorCount,
            MotorCommunicationAttempts,

            FirmwareVersion = 254,
            BootLoaderVersion
        }

        [Flags]
        public enum Status
        {
            Idle = 1,
            Moving = 2,
            Warnings = 4
        }
        [Flags]
        public enum Warnings
        {
            None = 0,
            PositionWindowNotReachedLastMovement = 1,
            PrematureStopLastMovement = 2,
            SafetyStopEngagedLastMovement = 4
        }

        public enum StopType
        {
            Normal,
            InstantStop
        }

        #endregion

        public MovementController(UInt16 address) : base(address) { }

        #region Commands

        /// <summary>
        /// <para>Start motor movement using movement controller. Command is attempted CommunicationAttempts times.</para>
        /// <para>Note:</para>
        /// <para>The command might be successful while returning CommandCurrentlyNotAvailable instead
        /// of CommandSuccessful. This will happen if a reply is not received in an attempt, but the 
        /// movement controller received the command.</para>
        /// </summary>
        /// <param name="bus">MotorBus the movement controller is on.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult Start(MotorBus bus)
        {
            return SendCommandRepeated(bus, (Byte)Command.Start);
        }

        /// <summary>
        /// Stop the movement. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the movement controller is on.</param>
        /// <param name="stopType">Type of stop to do.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult Stop(MotorBus bus, StopType stopType)
        {
            return SendCommandRepeated(bus, (Byte)Command.Stop, (Byte)stopType);
        }

        /// <summary>
        /// Write a register on the movement controller. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the movement controller is on.</param>
        /// <param name="register">Register to write.</param>
        /// <param name="value">Value to write.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult WriteRegister(MotorBus bus, Register register, Int32 value)
        {
            return SendCommandRepeated(bus, (Byte)Command.WriteRegister, (Byte)register, value);
        }

        /// <summary>
        /// Read a register on the movement controller. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the movement controller is on.</param>
        /// <param name="register">Register to read.</param>
        /// <param name="value">Value returned from motor.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult ReadRegister(MotorBus bus, Register register, out Int32 value)
        {
            return SendCommandRepeated(bus, out value, (Byte)Command.ReadRegister, (Byte)register);
        }

        /// <summary>
        /// Store a register on the movement controller. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the movement controller is on.</param>
        /// <param name="register">Register to store.</param>
        /// <param name="value">Value to store.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult StoreRegister(MotorBus bus, Register register, Int32 value)
        {
            return SendCommandRepeated(bus, (Byte)Command.StoreRegister, (Byte)register, value);
        }

        #endregion
    }
}
