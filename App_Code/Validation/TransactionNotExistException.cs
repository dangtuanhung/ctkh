using System;

namespace Validation
{
    public class TransactionNotExistException : Exception
    {
        public TransactionNotExistException()
            : base()
        {
        }

        public TransactionNotExistException(string txIdentifier)
            : base("Transaction does not exist: " + txIdentifier)
        {
        }
    }
}