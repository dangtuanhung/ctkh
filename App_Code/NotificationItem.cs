using System;

public class NotificationItem
{
    private string notificationRefNumber;
    private string description;
    private string txIdentifier;
    private string correspondentRefNumber;
    private string notificationType;
    private string payingAgent;
    private string payingAgentBranchCode;
    private string payingAgentDeptCode;
    private string payingAgentOperator;
    private string payingAgentOperatorName;
    private string beneIdentificationType;
    private string beneIdentificationNumber;
    private string beneIdIssueDate;
    private string beneIdExpiryDate;
    private string beneIdIssueCountry;
    private string paymentLocalTime;
    private string reasonForReversal;
    private string reversalLocalTime;
    private string messageText;
    private string reserved1;
    private string reserved2;
    private string reserved3;
    private string fileURL;
    private string paymentRefNo;
    private string rejectCode;

	public NotificationItem()
	{
		
	}

    public string NotificationRefNumber
    {
        get { return this.notificationRefNumber; }
        set { this.notificationRefNumber = value; }
    }

    public string Description
    {
        get { return this.description; }
        set { this.description = value; }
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

    public string NotificationType
    {
        get { return this.notificationType; }
        set { this.notificationType = value; }
    }

    public string PayingAgent
    {
        get { return this.payingAgent; }
        set { this.payingAgent = value; }
    }

    public string PayingAgentBranchCode
    {
        get { return this.payingAgentBranchCode; }
        set { this.payingAgentBranchCode = value; }
    }

    public string PayingAgentDeptCode
    {
        get { return this.payingAgentDeptCode; }
        set { this.payingAgentDeptCode = value; }
    }

    public string PayingAgentOperator
    {
        get { return this.payingAgentOperator; }
        set { this.payingAgentOperator = value; }
    }

    public string PayingAgentOperatorName
    {
        get { return this.payingAgentOperatorName; }
        set { this.payingAgentOperatorName = value; }
    }

    public string BeneIdentificationType
    {
        get { return this.beneIdentificationType; }
        set { this.beneIdentificationType = value; }
    }

    public string BeneIdentificationNumber
    {
        get { return this.beneIdentificationNumber; }
        set { this.beneIdentificationNumber = value; }
    }

    public string BeneIdIssueDate
    {
        get { return this.beneIdIssueDate; }
        set { this.beneIdIssueDate = value; }
    }

    public string BeneIdExpiryDate
    {
        get { return this.beneIdExpiryDate; }
        set { this.beneIdExpiryDate = value; }
    }

    public string BeneIdIssueCountry
    {
        get { return this.beneIdIssueCountry; }
        set { this.beneIdIssueCountry = value; }
    }

    public string PaymentLocalTime
    {
        get { return this.paymentLocalTime; }
        set { this.paymentLocalTime = value; }
    }

    public string ReasonForReversal
    {
        get { return this.reasonForReversal; }
        set { this.reasonForReversal = value; }
    }

    public string ReversalLocalTime
    {
        get { return this.reversalLocalTime; }
        set { this.reversalLocalTime = value; }
    }

    public string MessageText
    {
        get { return this.messageText; }
        set { this.messageText = value; }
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

    public string FileURL
    {
        get { return this.fileURL; }
        set { this.fileURL = value; }
    }

    public string PaymentRefNo
    {
        get { return this.paymentRefNo; }
        set { this.paymentRefNo = value; }
    }

    public string RejectCode
    {
        get { return this.rejectCode; }
        set { this.rejectCode = value; }
    }
}
