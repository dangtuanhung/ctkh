using System;

public interface IUTTxRequest : IUTRequest
{
    string TxIdentifier { get; set; }
    string CorrespondentRefNumber { get; set; }
}
