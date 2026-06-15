using System;

public class NotificationConfirmRequest : UTTxRequest
{
    private string txIdentifier;
    private string correspondentRefNumber;
    private string notificationRefNumber;
    private string reserved1;
    private string reserved2;
    private string reserved3;

	public NotificationConfirmRequest()
	{
		
	}

    public override string TxIdentifier
    {
        get { return this.txIdentifier; }
        set { this.txIdentifier = value; }
    }

    public override string CorrespondentRefNumber
    {
        get { return this.correspondentRefNumber; }
        set { this.correspondentRefNumber = value; }
    }

    public string NotificationRefNumber
    {
        get { return this.notificationRefNumber; }
        set { this.notificationRefNumber = value; }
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
