using System;

namespace Validation
{
    public class TransactionLockedException : Exception
    {
        public TransactionLockedException()
            : base()
        {
        }

        public TransactionLockedException(string txIdentifier)
            : base("Transaction locked: " + txIdentifier)
        {
        }
    }
}