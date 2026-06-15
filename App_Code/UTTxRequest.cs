using System;

public abstract class UTTxRequest : UTRequest, IUTTxRequest
{
    public abstract string TxIdentifier { get; set; }
    public abstract string CorrespondentRefNumber { get; set; }
}
