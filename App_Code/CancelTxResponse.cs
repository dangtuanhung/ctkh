using System;

public class CancelTxResponse : UTResponse
{
    private string txIdentifier;
    private string correspondentRefNumber;
    private string processingDateEST;
    private string reserved1;
    private string reserved2;
    private string reserved3;

    public CancelTxResponse()
    {

    }

    public string TxIdentifier
    {
        get { return this.txIdentifier; }
        set { this.txIdentifier = value; }
    }

    public string CorrespondentRefNumber
    {
        get { return this.correspondentRefNumber; }
        set { this.correspondentRefNumber = value; }
    }

    public string ProcessingDateEST
    {
        get { return this.processingDateEST; }
        set { this.processingDateEST = value; }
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
