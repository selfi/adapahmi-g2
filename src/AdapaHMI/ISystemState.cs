using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI
{
    public enum SystemState : int
    {
        OK,
        Warning,
        Error,
        Unknown
    }

    public interface ISystemState
    {
        SystemState State { get; }
    }
}
