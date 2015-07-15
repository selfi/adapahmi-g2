using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Motors
{
    // TODO: Write TimeoutException into comments
    public sealed class Motor : ProgrammableNode
    {
        #region Constants

        public const UInt16 MinMaxVelocity = 1;
        public const UInt16 MaxMaxVelocity = 8000;

        public const UInt32 MinAcceleration = 1;
        public const UInt32 MaxAcceleration = 32000000;

        public const UInt32 MaxMaxFollowError = 2000000000;

        #endregion

        #region Properties

        private Int32 position = 0;
        public Int32 Position
        {
            get
            {
                return position;
            }
            set
            {
                position = value;
            }
        }

        private Int32 encoderPosition = 0;
        public Int32 EncoderPosition
        {
            get
            {
                return encoderPosition;
            }
            set
            {
                encoderPosition = value;
            }
        }

        #endregion

        #region Enums

        new public enum Command
        {
            Move = 0,
            Stop = 1,
            WriteRegister = 2,
            ReadRegister = 3,
            StoreRegister = 4,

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
        public enum Register
        {
            Position = 0,
            TargetPosition,
            Mode,
            Status,
            Errors,
            Warnings,
            FollowError,
            EncoderPosition,

            InvertMotorDirection = 64,
            InvertEncoderDirection,
            MaxVelocity,
            Acceleration,
            CurrentScale,
            RunCurrent,
            StandbyCurrent,
            StandbyDelay,
            FullStepsPerRevolution,
            MaxFollowError,
            FreewheelModeOnError,

            DriverDeadTime = 128,
            DriverOffTime,
            DriverBlankingTime,
            DriverAdaptiveBlankingTime,
            DriverDecayTime,
            DriverDecayMode,
            DriverOverCurrentProtectionThreshold,
            DriverOverCurrentProtectionDeglitchTime,
            DriverLowSideGateDriveTime,
            DriverHighSideGateDriveTime,
            DriverLowSideGateDriveCurrent,
            DriverHighSideGateDriveCurrent,

            Address = 192,
            BaudRate,

            FirmwareVersion = 254,
            BootLoaderVersion
        }

        [Flags]
        public enum Status
        {
            AtPosition = 1,
            AtVelocity = 2,
            Accelerating = 4,
            Decelerating = 8,
            Errors = 16,
            Warnings = 32
        }
        [Flags]
        public enum Errors
        {
            None = 0,
            DriverOverTemperature = 1,
            DriverOverCurrent = 2,
            DriverFault = 4,
            LowMotorVoltage = 8,
            FollowErrorLimit = 16,
            EncoderMisalignment = 32
        }
        [Flags]
        public enum Warnings
        {
            None = 0,
            DriverOverTemperatureOccured = 1,
            LowMotorVoltageOccured = 2,
            FollowErrorLimitOccured = 4,
            EncoderMisalignmentOccured = 8,
            EncoderPositionLimitOccured = 16
        }
        public enum Mode
        {
            Freewheel,
            Passive,
            Positioning
        }
        public enum MovementType
        {
            Absolute,
            Relative
        }
        public enum StopType
        {
            Normal,
            InstantStop
        }

        #endregion

        /// <summary>
        /// Motor constructor
        /// </summary>
        /// <param name="address">Communication address of the motor.</param>
        public Motor(UInt16 address) : base(address) { }

        #region Helper methods

        /// <summary>
        /// Updates the stored position in the object from the value on the motor.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult UpdatePosition(MotorBus bus)
        {
            Int32 position = 0;
            CommandResult result = ReadRegister(bus, Register.Position, out position);
            if (result == CommandResult.CommandSuccessful)
            {
                Position = position;
            }
            return result;
        }

        /// <summary>
        /// Sets a new position on the motor and in the Motor object.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="position">Position to set.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult SetPosition(MotorBus bus, Int32 position)
        {
            CommandResult result = WriteRegister(bus, Register.Position, position);
            if (result == CommandResult.CommandSuccessful)
            {
                Position = position;
            }
            return result;
        }

        /// <summary>
        /// Updates the stored encoder position in the object from the value on the motor.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult UpdateEncoderPosition(MotorBus bus)
        {
            Int32 encoderPosition = 0;
            CommandResult result = ReadRegister(bus, Register.EncoderPosition, out encoderPosition);
            if (result == CommandResult.CommandSuccessful)
            {
                EncoderPosition = encoderPosition;
            }
            return result;
        }

        /// <summary>
        /// Sets a new encoder position on the motor and in the Motor object.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="encoderPosition">Encoder position to set.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult SetEncoderPosition(MotorBus bus, Int32 encoderPosition)
        {
            CommandResult result = WriteRegister(bus, Register.EncoderPosition, encoderPosition);
            if (result == CommandResult.CommandSuccessful)
            {
                EncoderPosition = encoderPosition;
            }
            return result;
        }

        #endregion

        #region Commands

        /// <summary>
        /// <para>Move the motor. Command is attempted CommunicationAttempts times.</para>
        /// <para>Note:</para>
        /// <para>The command might be successful while returning CommandCurrentlyNotAvailable instead
        /// of CommandSuccessful. This will happen if a reply is not received in an attempt, but the 
        /// motor received the command.</para>
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="movementType">Movement type to use.</param>
        /// <param name="position">Position to move to.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult Move(MotorBus bus, MovementType movementType, Int32 position)
        {
            return SendCommandRepeated(bus, (Byte)Command.Move, (Byte)movementType, position);
        }

        /// <summary>
        /// Stop the motor. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="stopType">Type of stop to do.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult Stop(MotorBus bus, StopType stopType)
        {
            return SendCommandRepeated(bus, (Byte)Command.Stop, (Byte)stopType);
        }

        /// <summary>
        /// <para>Write a register on the motor. Command is attempted CommunicationAttempts times.</para>
        /// <para>Note:</para>
        /// <para>If writing to Position, TargetPosition, or Mode register that causes a movement to start,
        /// be aware that the command might be successful while returning CommandCurrentlyNotAvailable instead
        /// of CommandSuccessful. This will happen if a reply is not received in an attempt, but the 
        /// motor received the command.</para>
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="register">Register to write.</param>
        /// <param name="value">Value to write.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult WriteRegister(MotorBus bus, Register register, Int32 value)
        {
            CommandResult result = SendCommandRepeated(bus, (Byte)Command.WriteRegister, (Byte)register, value);
            // Update Position and EncoderPosition
            if (result == CommandResult.CommandSuccessful)
            {
                if (register == Register.Position)
                {
                    Position = value;
                }
                else if (register == Register.EncoderPosition)
                {
                    EncoderPosition = value;
                }
            }
            return result;
        }

        /// <summary>
        /// Read a register on the motor. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
        /// <param name="register">Register to read.</param>
        /// <param name="value">Value returned from motor.</param>
        /// <returns>Result of the command.</returns>
        public CommandResult ReadRegister(MotorBus bus, Register register, out Int32 value)
        {
            CommandResult result = SendCommandRepeated(bus, out value, (Byte)Command.ReadRegister, (Byte)register);
            // Update Position and EncoderPosition
            if (result == CommandResult.CommandSuccessful)
            {
                if (register == Register.Position)
                {
                    Position = value;
                }
                else if (register == Register.EncoderPosition)
                {
                    EncoderPosition = value;
                }
            }
            return result;
        }

        /// <summary>
        /// Store a register on the motor. Command is attempted CommunicationAttempts times.
        /// </summary>
        /// <param name="bus">MotorBus the motor is on.</param>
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