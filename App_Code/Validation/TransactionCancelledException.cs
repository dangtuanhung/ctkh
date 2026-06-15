using System;

namespace Validation
{
    public class TransactionCancelledException : Exception
    {
        public TransactionCancelledException()
            : base()
        {
        }

        public TransactionCancelledException(string txIdentifier)
            : base("Transaction already cancelled: " + txIdentifier)
        {
        }
    }
}