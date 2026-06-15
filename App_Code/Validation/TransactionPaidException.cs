using System;

namespace Validation
{
    public class TransactionPaidException : Exception
    {
        public TransactionPaidException()
            : base()
        {
        }

        public TransactionPaidException(string txIdentifier)
            : base("Transaction already paid: " + txIdentifier)
        {
        }
    }
}