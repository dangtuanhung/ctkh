using System;

namespace Validation
{
    public class SignatureException : Exception
    {
        public SignatureException()
            : base()
        {
        }

        public SignatureException(string txData)
            : base("Invalid signature for tx data: " + txData)
        {
        }
    }
}