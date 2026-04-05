using System;

namespace GameOfLife.Core.Exceptions
{
    public class MaxIterationsExceededException : Exception
    {
        public MaxIterationsExceededException()
        {
        }

        public MaxIterationsExceededException(string message)
            : base(message)
        {
        }

        public MaxIterationsExceededException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
