using System;

public class InfoModifyRequest : UTTxRequest
{
    private string txIdentifier;
    private string correspondentRefNumber;
    private string beneFirstName;
    private string beneMidName;
    private string beneLastName;
    private string beneSecondLastName;
    private string beneAddress1;
    private string beneAddress2;
    private string beneCity;
    private string beneState;
    private string benePostalCode;
    private string benePhone;
    private string beneIdentificationNumber;
    private string accountNumber;
    private string accountType;
    private string payingAgentBranchCode;
    private string reserved1;
    private string reserved2;
    private string reserved3;

    public InfoModifyRequest()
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

    public string BeneFirstName
    {
        get { return this.beneFirstName; }
        set { this.beneFirstName = value; }
    }

    public string BeneMidName
    {
        get { return this.beneMidName; }
        set { this.beneMidName = value; }
    }

    public string BeneLastName
    {
        get { return this.beneLastName; }
        set { this.beneLastName = value; }
    }

    public string BeneSecondLastName
    {
        get { return this.beneSecondLastName; }
        set { this.beneSecondLastName = value; }
    }

    public string BeneAddress1
    {
        get { return this.beneAddress1; }
        set { this.beneAddress1 = value; }
    }

    public string BeneAddress2
    {
        get { return this.beneAddress2; }
        set { this.beneAddress2 = value; }
    }

    public string BeneCity
    {
        get { return this.beneCity; }
        set { this.beneCity = value; }
    }

    public string BeneState
    {
        get { return this.beneState; }
        set { this.beneState = value; }
    }

    public string BenePostalCode
    {
        get { return this.benePostalCode; }
        set { this.benePostalCode = value; }
    }

    public string BenePhone
    {
        get { return this.benePhone; }
        set { this.benePhone = value; }
    }

    public string BeneIdentificationNumber
    {
        get { return this.beneIdentificationNumber; }
        set { this.beneIdentificationNumber = value; }
    }

    public string AccountNumber
    {
        get { return this.accountNumber; }
        set { this.accountNumber = value; }
    }

    public string AccountType
    {
        get { return this.accountType; }
        set { this.accountType = value; }
    }

    public string PayingAgentBranchCode
    {
        get { return this.payingAgentBranchCode; }
        set { this.payingAgentBranchCode = value; }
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
