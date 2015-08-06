using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SUSI.Library;

namespace AdapaHMI
{
    class OutputPins
    {
        private static bool initialized = false;
        public static bool Initialized
        {
            get
            {
                return initialized;
            }
            private set
            {
                initialized = value;
            }
        }
        public static bool Initialize()
        {
            try
            {
                if (!SUSI_DLL.SusiDllInit())
                {
                    throw new Exception();
                }
                if (SUSI_GPIO.SusiIOAvailable() != 1)
                {
                    throw new Exception();
                }

                unsafe
                {
                    UInt32 pinDirAfterSet;
                    for (byte i = 0; i < Properties.Settings.Default.GPIOPins.Count; i++)
                    {
                        if (!SUSI_GPIO.SusiIOSetDirection(i, 0, &pinDirAfterSet))
                        {
                            throw new Exception();
                        }
                    }
                }
            }
            catch
            {
                Initialized = false;
                return false;
            }
            return true;
        }

        public static bool Deinitialize()
        {
            try
            {
                if (!SUSI_DLL.SusiDllUnInit())
                {
                    throw new Exception();
                }
            }
            catch 
            {
                return false;
            }
            return true;
        }

        public static bool SetPin(string pinName, bool active)
        {
            try
            {
                byte pinNumber = (byte)Properties.Settings.Default.GPIOPins.IndexOf(pinName);
                if (pinNumber < 0)
                    return false;

                if (!SUSI_GPIO.SusiIOWriteEx(pinNumber, active ? 1 : 0))
                {
                    throw new Exception();
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
