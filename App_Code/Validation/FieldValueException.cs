using System;

namespace Validation
{
    public class FieldValueException : Exception
    {
        public FieldValueException()
            : base()
        {
        }

        public FieldValueException(string fieldName)
            : base("Invalid input: " + fieldName)
        {
        }
    }
}