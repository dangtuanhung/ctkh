using System;

using log4net;
using log4net.Core;
public class ValidateAccountRequest : UTRequest
{
    private string correspondentRefNumber;
    private string accountNumber;
    private string accountType;
    private string paymentCurrency;
    private string beneFirstName;
    private string beneMidName;
    private string beneLastName;
    private string beneSecondLastName;
    private string reserved1;
    private string reserved2;
    private string reserved3;

    public ValidateAccountRequest()
    {

    }

    public string CorrespondentRefNumber
    {
        get { return this.correspondentRefNumber; }
        set { this.correspondentRefNumber = value; }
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

    public string PaymentCurrency
    {
        get { return this.paymentCurrency; }
        set { this.paymentCurrency = value; }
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
