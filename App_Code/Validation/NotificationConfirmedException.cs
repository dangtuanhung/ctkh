using System;

namespace Validation
{
    public class NotificationConfirmedException : Exception
    {
        public NotificationConfirmedException()
            : base()
        {
        }

        public NotificationConfirmedException(string notificationRefNumber)
            : base("Notification already confirmed: " + notificationRefNumber)
        {
        }
    }
}