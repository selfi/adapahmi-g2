using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

using Adapa.Mould;

namespace AdapaHMI.Managers
{
    public class PositionSynchronizationManager
    {
        private MovementController movementController;
        private Motor[] motors;
        private SemaphoreSlim positionSynchronizationLock = new SemaphoreSlim(1, 1);

        public PositionSynchronizationManager(MovementController movementController, Motor[] motors)
        {
            if (movementController == null) throw new ArgumentNullException();
            if (motors == null) throw new ArgumentNullException();

            this.movementController = movementController;
            this.motors = motors;
        }

        public async Task<bool> SynchronizePositions()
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
                for (int i = 0; i < motors.Length; i++)
                {
                    if (!motors[i].IsResponding)
                    {
                        synchronizationFailed = true;
                        continue;
                    }
                    try
                    {
                        await SynchronizePosition(movementControllerPositions, motors[i]);
                    }
                    catch (TimeoutException)
                    {
                        synchronizationFailed = true;
                    }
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
                    await SynchronizePosition(movementControllerPositions, motor);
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

        private async Task SynchronizePosition(int[] movementControllerPositions, Motor motor)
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
                }
                // Otherwise update movement controller
                else
                {
                    if (motorPosition != movementControllerPositions[motorIndex])
                    {
                        await movementController.WritePositionsAsync((ushort)motorIndex, new int[] { motorPosition });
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
            }
        }
    }
}
