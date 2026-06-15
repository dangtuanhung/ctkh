using System;

namespace Validation
{
    public class MissingFieldException : Exception
    {
        public MissingFieldException()
            : base()
        {
        }

        public MissingFieldException(string fieldName)
            : base("Mandatory field missing: " + fieldName)
        {
        }
    }
}