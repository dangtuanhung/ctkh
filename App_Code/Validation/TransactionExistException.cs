using System;

namespace Validation
{
    public class TransactionExistException : Exception
    {
        public TransactionExistException()
            : base()
        {
        }

        public TransactionExistException(string txIdentifier)
            : base("TX already exists: " + txIdentifier)
        {
        }
    }
}