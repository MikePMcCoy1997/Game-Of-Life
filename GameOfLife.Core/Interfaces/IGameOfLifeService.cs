using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife.Core.Interfaces
{
    public interface IGameOfLifeService
    {
        bool[][] GetNextState(bool[][] current);
        bool[][] GetNthState(bool[][] initial, int n);
        bool[][] GetFinalState(bool[][] initial, int maxIterations = 1000);
    }
}
