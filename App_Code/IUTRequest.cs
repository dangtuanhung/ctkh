using System;

public interface IUTRequest
{
    string MachineId { get; set; }
    string MachinePassword { get; set; }
    string CorrespondentCode { get; set; }
    int GetTxSource();
}
