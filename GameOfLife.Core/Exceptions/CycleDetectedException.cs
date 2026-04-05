using System;

namespace GameOfLife.Core.Exceptions
{
    public class CycleDetectedException : Exception
    {
        public CycleDetectedException()
        {
        }

        public CycleDetectedException(string message)
            : base(message)
        {
        }

        public CycleDetectedException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
