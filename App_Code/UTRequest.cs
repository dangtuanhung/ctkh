using System;

public abstract class UTRequest : IUTRequest
{
    private string machineId;
    private string machinePassword;
    private string correspondentCode;

    public UTRequest()
	{
		
	}

    public string MachineId
    {
        get { return this.machineId; }
        set { this.machineId = value; }
    }

    public string MachinePassword
    {
        get { return this.machinePassword; }
        set { this.machinePassword = value; }
    }

    public string CorrespondentCode
    {
        get { return this.correspondentCode; }
        set { this.correspondentCode = value; }
    }

    public int GetTxSource()
    {
        return TxSource.GetTxSource(this);
    }

    public bool IsUniTeller()
    {
        return TxSource.IsUniTeller(this);
    }

    public bool IsTNMonex()
    {
        return TxSource.IsTNMonex(this);
    }

    public bool IsXoom()
    {
        return TxSource.IsXoom(this);
    }

    public bool IsMoneyPolo()
    {
        return TxSource.IsMoneyPolo(this);
    }

    public bool IsPay2Home()
    {
        return TxSource.IsPay2Home(this);
    }

    public bool IsUnidos()
    {
        return TxSource.IsUnidos(this);
    }
    public bool IsVCBR()
    {
        return TxSource.IsVCBR(this);
    }
    public bool IsVCBM()
    {
        return TxSource.IsVCBM(this);
    }
    public bool IsBPR()
    {
        return TxSource.IsBPR(this);
    }
    public bool IsTFW()
    {
        return TxSource.IsTFW(this);
    }
}
