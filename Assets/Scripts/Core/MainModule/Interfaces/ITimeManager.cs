using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UApp.Core.Main.Interfaces
{
    public interface ITimeManager
    {
        long CurrentTime { get; }
        long NextMidnight { get; }
    }
}
