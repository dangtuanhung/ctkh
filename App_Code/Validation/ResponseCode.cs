using System;

namespace Validation
{
    public static class ResponseCode
    {
        public const int SUCCESSFUL = 0;
        public const int DUPLICATE_TRANSACTION = 11102001;
        public const int TRANSACTION_CANCELLED = 11102004;
        public const int TRANSACTION_CONFIRMED = 11102006;
        public const int INVALID_LOCATION = 11104001;
        public const int INVALID_PAYMENT_ATTRIBUTES = 11104002;
        public const int TRANSACTION_EXISTED = 11104003;
        public const int INVALID_AMOUNT = 11104004;
        public const int INVALID_ACCOUNT = 11104005;
        public const int TRANSACTION_NOT_FOUND = 11104006;
        public const int INVALID_OPERATION = 11104007;
        public const int NOTIFICATION_REF_NOT_FOUND = 11104008;
        public const int ACCOUNT_SUSPENDED = 11107001;
        public const int MISSING_FIELD = 19903001;
        public const int FIELD_FORMAT_ERROR = 19903005;
        public const int FIELD_VALUE_ERROR = 19903009;
        public const int PASSWORD_RESET = 19905001;
        public const int SERVER_MAINTENANCE = 19906001;
        public const int SYSTEM_FAILURE = 19906002;
        public const int CRITICAL_ERROR = 19906003;
        public const int SYSTEM_UNAVAILABLE = 19906004;
        public const int NETWORK_PROBLEM = 19906005;
        public const int MALICIOUS_ACCESS = 19907002;
        public const int AUTHENTICAION_FAILURE = 19907003;
    }
}
