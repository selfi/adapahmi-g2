using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

using Adapa.Mould;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace AdapaHMI.Managers
{
    public class PositionsManager : INotifyPropertyChanged
    {
        public int[] Positions
        {
            get
            {
                lock (positionsLock)
                {
                    return positions.Clone() as int[];
                }
            }
        }
        private int[] positions;
        private object positionsLock = new object();

        public bool Synchronized
        {
            get
            {
                return synchronized;
            }
            private set
            {
                if (value != synchronized)
                {
                    synchronized = value;
                    OnPropertyChanged("Synchronized");
                }
            }
        }
        private bool synchronized = false;

        private MovementController movementController;
        private Motor[] motors;
        private SemaphoreSlim positionSynchronizationLock = new SemaphoreSlim(1, 1);

        public PositionsManager(MovementController movementController, Motor[] motors)
        {
            if (movementController == null) throw new ArgumentNullException();
            if (motors == null) throw new ArgumentNullException();

            this.movementController = movementController;
            this.motors = motors;
            this.positions = Enumerable.Repeat(0, motors.Length).ToArray();

            movementController.PropertyChanged += MovementController_PropertyChanged;
            foreach (Motor motor in motors)
            {
                motor.PropertyChanged += Motor_PropertyChanged;
            }
        }

        private Task MovementController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            MovementController movementController = sender as MovementController;

            switch (e.PropertyName)
            {
                case "IsResponding":
                    if (!movementController.IsResponding)
                    {
                        Synchronized = false;
                    }
                    break;
            }
            return Task.FromResult(0);
        }

        private Task Motor_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Motor motor = sender as Motor;

            switch (e.PropertyName)
            {
                case "IsResponding":
                    if (!motor.IsResponding)
                    {
                        Synchronized = false;
                    }
                    break;
            }
            return Task.FromResult(0);
        }

        public async Task<bool> SynchronizeAllPositions()
        {
            await positionSynchronizationLock.WaitAsync();
            try
            {
                if (!movementController.IsResponding) return false;
                int[] movementControllerPositions;
                try
                {
                    movementControllerPositions = await movementController.ReadPositionsAsync(0, (ushort)motors.Length);
                }
                catch (TimeoutException)
                {
                    return false;
                }
                bool synchronizationFailed = false;
                bool positionsChanged = false;
                for (int i = 0; i < motors.Length; i++)
                {
                    if (!motors[i].IsResponding)
                    {
                        synchronizationFailed = true;
                        continue;
                    }
                    try
                    {
                        if (await SynchronizePosition(movementControllerPositions, motors[i]))
                        {
                            positionsChanged = true;
                        }
                    }
                    catch (TimeoutException)
                    {
                        synchronizationFailed = true;
                    }
                }
                if (positionsChanged)
                {
                    OnPropertyChanged("Positions");
                }
                if (synchronizationFailed)
                {
                    return false;
                }
                try
                {
                    await movementController.ClearWarnings(MovementControllerWarnings.InitializationNeeded);
                }
                catch (TimeoutException)
                {
                    return false;
                }
                Synchronized = true;
                return true;
            }
            finally
            {
                positionSynchronizationLock.Release();
            }
        }

        public async Task<bool> SynchronizePosition(Motor motor)
        {
            await positionSynchronizationLock.WaitAsync();
            try
            {
                if (!movementController.IsResponding) return false;
                if (!motor.IsResponding) return false;
                try
                {
                    int[] movementControllerPositions = await movementController.ReadPositionsAsync(0, (ushort)motors.Length);
                    if (await SynchronizePosition(movementControllerPositions, motor))
                    {
                        OnPropertyChanged("Positions");
                    }
                }
                catch (TimeoutException)
                {
                    return false;
                }
                return true;
            }
            finally
            {
                positionSynchronizationLock.Release();
            }
        }

        // Returns whether positions[] is changed
        private async Task<bool> SynchronizePosition(int[] movementControllerPositions, Motor motor)
        {
            int motorIndex = Array.FindIndex(motors, (m) => m.Address == motor.Address);
            if (motorIndex == -1) throw new ArgumentException();

            // Get position from motor (before warnings!)
            int motorPosition = await motor.ReadRegisterAsync(MotorRegister.Position);
            // Get warnings from motor
            MotorWarnings warnings = (MotorWarnings)(await motor.ReadRegisterAsync(MotorRegister.Warnings));
            if (movementControllerPositions.Any(position => position != 0))
            {
                // In a shape
                // Initialize motor from movement controller if InitializationNeeded warning or EncoderMisalignment warning
                if (warnings.HasFlag(MotorWarnings.InitializationNeeded) || warnings.HasFlag(MotorWarnings.EncoderMisalignmentHasOccurred))
                {
                    await motor.InitializeAsync(movementControllerPositions[motorIndex], movementControllerPositions[motorIndex], true);
                    lock (positionsLock)
                    {
                        if (positions[motorIndex] != movementControllerPositions[motorIndex])
                        {
                            positions[motorIndex] = movementControllerPositions[motorIndex];
                            return true;
                        }
                    }
                }
                // Otherwise update movement controller
                else if (motorPosition != movementControllerPositions[motorIndex])
                {
                    await movementController.WritePositionsAsync((ushort)motorIndex, new int[] { motorPosition });
                    lock (positionsLock)
                    {
                        if (positions[motorIndex] != motorPosition)
                        {
                            positions[motorIndex] = motorPosition;
                            return true;
                        }
                    }
                }
                else
                {
                    lock (positionsLock)
                    {
                        if (positions[motorIndex] != movementControllerPositions[motorIndex])
                        {
                            positions[motorIndex] = movementControllerPositions[motorIndex];
                            return true;
                        }
                    }
                }
            }
            else
            {
                // Either at zero, calibrating, calibration finished without movement controller updating, or movement started and stopped without positions on movement controller being updated
                if (motorPosition != 0 || warnings.HasFlag(MotorWarnings.InitializationNeeded) || warnings.HasFlag(MotorWarnings.EncoderMisalignmentHasOccurred))
                {
                    // Initialize motor if it is not at zero or if it has a InitializationNeeded warning or EncoderMisalignment warning
                    await motor.InitializeAsync(movementControllerPositions[motorIndex], movementControllerPositions[motorIndex], true);
                }
                lock (positionsLock)
                {
                    if (positions[motorIndex] != movementControllerPositions[motorIndex])
                    {
                        positions[motorIndex] = movementControllerPositions[motorIndex];
                        return true;
                    }
                }
            }
            return false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
