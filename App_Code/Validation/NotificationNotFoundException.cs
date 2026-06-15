using System;

namespace Validation
{
    public class NotificationNotFoundException : Exception
    {
        public NotificationNotFoundException()
            : base()
        {
        }

        public NotificationNotFoundException(string notificationRefNumber)
            : base("Notification reference number not found: " + notificationRefNumber)
        {
        }
    }
}