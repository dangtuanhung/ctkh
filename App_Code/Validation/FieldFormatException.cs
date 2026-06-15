using System;

namespace Validation
{
    public class FieldFormatException : Exception
    {
        public FieldFormatException()
            : base()
        {
        }

        public FieldFormatException(string fieldName)
            : base("Field format error: " + fieldName)
        {
        }
    }
}