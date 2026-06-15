using System;

public static class DeliveryPartner
{
    public const string PARTNER_CODE_DEFAULT = "Vietcombank";
    public const int PARTNER_ID_DEFAULT = 0;
    public const string PARTNER_CODE_TEST = "Test";
    public const int PARTNER_ID_TEST = 1;
    public const string PARTNER_CODE_SACOMBANK = "Sacombank";
    public const int PARTNER_ID_SACOMBANK = 2;
    public const string PARTNER_CODE_DONGA = "DongA";
    public const int PARTNER_ID_DONGA = 3;
    public const string PARTNER_CODE_SACOMBANK_CAMBODIA = "SacomCam";
    public const int PARTNER_ID_SACOMBANK_CAMBODIA = 4;
    public const string PARTNER_CODE_VCBR = "VCBR";
    public const int PARTNER_ID_VCBR = 5;
    public const int PARTNER_ID_HDBANK = 6;
    public const string PARTNER_CODE_HDBANK = "HDBANK";
    public static int GetPartnerID(CreateTxRequest request)
    {
        if (request == null) return PARTNER_ID_DEFAULT;
        if (request.IsTNMonex())
            return GetPartnerID(request.DeliveryPartnerCode);
        return PARTNER_ID_DEFAULT;
    }

    public static int GetPartnerID(string partnerCode)
    {
        if (IsTest(partnerCode))
            return PARTNER_ID_TEST;
        else if (IsSacombank(partnerCode))
            return PARTNER_ID_SACOMBANK;
        else if (IsDongA(partnerCode))
            return PARTNER_ID_DONGA;
        else if (IsSacombankCambodia(partnerCode))
            return PARTNER_ID_SACOMBANK_CAMBODIA;
        else if (IsVCBR(partnerCode))
            return PARTNER_ID_VCBR;
        else if (IsHDBank(partnerCode))
            return PARTNER_ID_HDBANK;
        return PARTNER_ID_DEFAULT;
    }
    public static bool IsVCBR(string partnerCode)
    {
        return String.Compare(partnerCode, PARTNER_CODE_VCBR, true) == 0;
    }

    public static bool IsTest(string partnerCode)
    {
        return String.Compare(partnerCode, PARTNER_CODE_TEST, true) == 0;
    }

    public static bool IsSacombank(string partnerCode)
    {
        return String.Compare(partnerCode, PARTNER_CODE_SACOMBANK, true) == 0;
    }

    public static bool IsDongA(string partnerCode)
    {
        return String.Compare(partnerCode, PARTNER_CODE_DONGA, true) == 0;
    }

    public static bool IsSacombankCambodia(string partnerCode)
    {
        return String.Compare(partnerCode, PARTNER_CODE_SACOMBANK_CAMBODIA, true) == 0;
    }

    public static bool IsHDBank(string partnerCode)
    {
        return String.Compare(partnerCode.ToUpper(), PARTNER_CODE_HDBANK, true) == 0;
    }
}
