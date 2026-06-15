using System;

public static class TxSource
{
    public const int SOURCE_VCB = 0;
    public const int SOURCE_UNITELLER = 1;
    public const int SOURCE_TNMONEX = 2;
    public const int SOURCE_XOOM = 3;
    public const int SOURCE_MONEYPOLO = 4;
    public const int SOURCE_PAY2HOME = 5;
    public const int SOURCE_UNIDOS = 6;
    public const int SOURCE_VCBR = 7;
    public const int SOURCE_VCBM = 8;
    public const int SOURCE_BPR = 9;
    public const int SOURCE_TFW = 10;

    public static int GetTxSource(UTRequest request)
    {
        if (IsUniTeller(request))
            return SOURCE_UNITELLER;
        else if (IsTNMonex(request))
            return SOURCE_TNMONEX;
        else if (IsXoom(request))
            return SOURCE_XOOM;
        else if (IsMoneyPolo(request))
            return SOURCE_MONEYPOLO;
        else if (IsPay2Home(request))
            return SOURCE_PAY2HOME;
        else if (IsUnidos(request))
            return SOURCE_UNIDOS;
        else if (IsVCBR(request))
            return SOURCE_VCBR;
        else if (IsVCBM(request))
            return SOURCE_VCBM;
        else if (IsBPR(request))
            return SOURCE_BPR;
        else if (IsTFW(request))
            return SOURCE_TFW;
        else
            return SOURCE_VCB;
    }

    public static bool IsUniTeller(UTRequest request)
    {
        return request != null && request.MachineId == "UTMachine1";
    }

    public static bool IsTNMonex(UTRequest request)
    {
        return request != null && request.MachineId == "TNMachine1";
    }

    public static bool IsXoom(UTRequest request)
    {
        return request != null && (request.MachineId != null && request.MachineId.StartsWith("XMachine"));
    }

    public static bool IsMoneyPolo(UTRequest request)
    {
        return request != null && request.MachineId == "MPMachine1";
    }

    public static bool IsPay2Home(UTRequest request)
    {
        return request != null && request.MachineId == "PHMachine1";
    }

    public static bool IsUnidos(UTRequest request)
    {
        return request != null && request.MachineId == "UDMachine1";
    }
    public static bool IsVCBR(UTRequest request)
    {
        return request != null && request.MachineId == "VCBRMachine1";
    }
    public static bool IsVCBM(UTRequest request)
    {
        return request != null && request.MachineId == "VCBMMachine1";
    }
    public static bool IsBPR(UTRequest request)
    {
        return request != null 
            && (request.MachineId == "BPRMachine1" || request.MachineId == "BPRMachine");
    }
    public static bool IsTFW(UTRequest request)
    {
        return request != null
               && (request.MachineId == "TFWMachine" || request.MachineId == "TFWMachine1");
    }

}
