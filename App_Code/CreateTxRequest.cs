using System;

public class CreateTxRequest : UTTxRequest
{
    private string txIdentifier;
    private string correspondentRefNumber;
    private string originalCompanyCode;
    private string originalAmount;
    private string originalCurrency;
    private string paymentAmount;
    private string paymentCurrency;
    private string paymentCountry;
    private string paymentType;
    private string paymentLocation;
    private string accountNumber;
    private string accountType;
    private string payingAgentBranchCode;
    private string content;
    private string beneFirstName;
    private string beneMidName;
    private string beneLastName;
    private string beneSecondLastName;
    private string beneAddress1;
    private string beneAddress2;
    private string beneCity;
    private string beneState;
    private string beneCountry;
    private string benePostalCode;
    private string benePhone;
    private string beneIdentificationNumber;
    private string beneBankCode;
    private string beneBankName;
    private string bene2FirstName;
    private string bene2MidName;
    private string bene2LastName;
    private string bene2SecondLastName;
    private string bene2Phone;
    private string beneDateOfBirth;
    private string senderFirstName;
    private string senderMidName;
    private string senderLastName;
    private string senderSecondLastName;
    private string senderDateOfBirth;
    private string signature;
    private string reserved1;
    private string reserved2;
    private string reserved3;
    private string deliveryPartnerCode;

    public CreateTxRequest()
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

    public string OriginalCompanyCode
    {
        get { return this.originalCompanyCode; }
        set { this.originalCompanyCode = value; }
    }

    public string OriginalAmount
    {
        get { return this.originalAmount; }
        set { this.originalAmount = value; }
    }

    public string OriginalCurrency
    {
        get { return this.originalCurrency; }
        set { this.originalCurrency = value; }
    }

    public string PaymentAmount
    {
        get { return this.paymentAmount; }
        set { this.paymentAmount = value; }
    }

    public string PaymentCurrency
    {
        get { return this.paymentCurrency; }
        set { this.paymentCurrency = value; }
    }

    public string PaymentCountry
    {
        get { return this.paymentCountry; }
        set { this.paymentCountry = value; }
    }

    public string PaymentType
    {
        get { return this.paymentType; }
        set { this.paymentType = value; }
    }

    public string PaymentLocation
    {
        get { return this.paymentLocation; }
        set { this.paymentLocation = value; }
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

    public string Content
    {
        get { return this.content; }
        set { this.content = value; }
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

    public string BeneCountry
    {
        get { return this.beneCountry; }
        set { this.beneCountry = value; }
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

    public string BeneBankCode
    {
        get { return this.beneBankCode; }
        set { this.beneBankCode = value; }
    }

    public string BeneBankName
    {
        get { return this.beneBankName; }
        set { this.beneBankName = value; }
    }

    public string Bene2FirstName
    {
        get { return this.bene2FirstName; }
        set { this.bene2FirstName = value; }
    }

    public string Bene2MidName
    {
        get { return this.bene2MidName; }
        set { this.bene2MidName = value; }
    }

    public string Bene2LastName
    {
        get { return this.bene2LastName; }
        set { this.bene2LastName = value; }
    }

    public string Bene2SecondLastName
    {
        get { return this.bene2SecondLastName; }
        set { this.bene2SecondLastName = value; }
    }

    public string Bene2Phone
    {
        get { return this.bene2Phone; }
        set { this.bene2Phone = value; }
    }

    public string BeneDateOfBirth
    {
        get { return this.beneDateOfBirth; }
        set { this.beneDateOfBirth = value; }
    }

    public string SenderFirstName
    {
        get { return this.senderFirstName; }
        set { this.senderFirstName = value; }
    }

    public string SenderMidName
    {
        get { return this.senderMidName; }
        set { this.senderMidName = value; }
    }

    public string SenderLastName
    {
        get { return this.senderLastName; }
        set { this.senderLastName = value; }
    }

    public string SenderSecondLastName
    {
        get { return this.senderSecondLastName; }
        set { this.senderSecondLastName = value; }
    }

    public string SenderDateOfBirth
    {
        get { return this.senderDateOfBirth; }
        set { this.senderDateOfBirth = value; }
    }

    public string Signature
    {
        get { return this.signature; }
        set { this.signature = value; }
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

    public string DeliveryPartnerCode
    {
        get { return this.deliveryPartnerCode; }
        set { this.deliveryPartnerCode = value; }
    }

    public int GetDeliveryPartnerID()
    {
        return DeliveryPartner.GetPartnerID(this);
    }
}
