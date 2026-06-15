using System;

namespace Validation
{
    public class TemporaryException : Exception
    {
        public TemporaryException()
            : base()
        {
        }

        public TemporaryException(string message)
            : base(message)
        {
        }
    }
}