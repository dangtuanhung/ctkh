using System;

public class NotificationResponse : UTResponse
{
    private NotificationItem[] notificationData;
    private string reserved1;
    private string reserved2;
    private string reserved3;

	public NotificationResponse()
	{
		
	}

    public NotificationItem[] NotificationData
    {
        get { return this.notificationData; }
        set { this.notificationData = value; }
    }

    public string Reserved1
    {
        get { return this.reserved1; }
        set { this.reserved1 = value; }
    }

    public string Reserved2
    {
        get { return this.reserved2; }
        set { this.reserved2 = value; }
    }

    public string Reserved3
    {
        get { return this.reserved3; }
        set { this.reserved3 = value; }
    }
}
