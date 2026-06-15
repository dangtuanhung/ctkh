using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VCB.ESB.HostDateInfo.v10;
using VCB.ESB;
using VCB.ESB.DDAcctInfo.v10;
using VCB.ESB.ExchangeRate.v10;
using log4net;
using log4net.Core;
/// <summary>
/// Summary description for EsbUtil
/// </summary>
namespace Validation
{
    public class EsbUtil
    {
        private static ILog logRoot = LogManager.GetLogger("root");
        private static string SERVICE_VERSION = "2.0";
        private static string FORM_ID = "H2H";
        private static string FORM_NAME = "Host2Host";
        private static string USER_ID = "HOST2HOST";
        private static string TELLER_ID = "5106";
        private static string BRANCH_NUMBER = "6800";

        private const int REMARK_LENGHT = 257;

        public static string GenRandomSequence()
        {
            Random rand = new Random();
            Int32 seq = rand.Next(0, 99999);
            return seq.ToString();
        }

        public static string GenMessageID()
        {
            return Guid.NewGuid().ToString();
        }

        public static bool CheckOldAccount(string acct)
        {
            if (!String.IsNullOrEmpty(acct))
            {
                char[] myChars = { '0' };
                string temp = acct.TrimStart(myChars);
                if (temp.Length > 10)
                {
                    return true; // Tai Khoan cu
                }
            }
            return false; // Tai Khoan moi
        }
        private static ExchangeRateInqReqType CreateExchangeRateHeader(string currency)
        {
            ExchangeRateInqReqType request = new ExchangeRateInqReqType();
            request.ServiceHeader = new VCB.ESB.ExchangeRate.v10.ServiceHeaderType();
            request.ServiceHeader.ServiceVersion = "1.0";
            request.ServiceHeader.CreateTime = DateTime.Now;
            request.ServiceHeader.MessageID = System.Guid.NewGuid().ToString();
            request.ServiceHeader.CorrelationID = "";
            request.ServiceHeader.ParentMessageID = "";
            request.ServiceHeader.FromID = new VCB.ESB.ExchangeRate.v10.FromIDType();
            request.ServiceHeader.FromID.ID = FORM_ID;
            request.ServiceHeader.FromID.Name = FORM_NAME;
            request.ServiceHeader.Signature = "";

            request.PayloadInqReq = new VCB.ESB.ExchangeRate.v10.PayloadInqReqType();
            request.PayloadInqReq.HeaderForClient = new VCB.ESB.ExchangeRate.v10.HeaderForClientType();
            request.PayloadInqReq.HeaderForClient.UserID = USER_ID;
            request.PayloadInqReq.HeaderForClient.TellerID = "5105";
            request.PayloadInqReq.HeaderForClient.BranchNumber = "06800";
            request.PayloadInqReq.HeaderForClient.SequenceNumber = System.Guid.NewGuid().ToString();
            request.PayloadInqReq.CurCode = currency;

            return request;
        }
        public static decimal[] ExchangeRate_Inquiry(string currency)
        {

            DateTime start = DateTime.Now;
            ExchangeRateInqReqType request = CreateExchangeRateHeader(currency);
            ExchangeRateInqResType response = null;
            decimal buyRate = 0;
            decimal sellRate = 0;
            decimal midRate = 0;
            try
            {
                logRoot.Info("ExchangeRate_Inquiry ===> call ESB ==>" + request);
                response = VCB.ESB.Parameter.ExchangeRate_Inquiry_v10(request);
            }
            catch (Exception ex)
            {
                logRoot.Info("Exception ExchangeRate_Inquiry " + ex.Message);

                Logger.LogMessage("ExchangeRate_Inquiry" + "|MsgID=" + request.ServiceHeader.MessageID + " ->", ex.Message);
            }

            if (response != null && response.ResponseStatus.Status == "0")
            {
                logRoot.Info("ESB response => " + response.ResponseStatus.Status);

                foreach (ExchangeRateInfoType info in response.PayloadInqRes.ExchangeRateInfo)
                {
                    if (info.CurCode == currency)
                    {
                        buyRate = info.NoteVariance.Buy;
                        sellRate = info.AppXferVariance.Sell;
                        midRate = info.AppXferVariance.Buy;
                    }

                }
                return new decimal[] { buyRate, sellRate, midRate };
            }

            return null;
        }
        public static object[] DDAcctInfoInquiry(string Account, string AccountType)
        {
            object[] data = new object[39];

            VCB.ESB.DDAcctInfo.v10.DDAcctInfoInqReqType request = new VCB.ESB.DDAcctInfo.v10.DDAcctInfoInqReqType();
            request.ServiceHeader = new VCB.ESB.DDAcctInfo.v10.ServiceHeaderType();
            request.ServiceHeader.ServiceVersion = "1.0";
            request.ServiceHeader.CreateTime = DateTime.Now;
            request.ServiceHeader.MessageID = GenMessageID();
            request.ServiceHeader.CorrelationID = " ";
            request.ServiceHeader.ParentMessageID = " ";
            request.ServiceHeader.FromID = new VCB.ESB.DDAcctInfo.v10.FromIDType();
            request.ServiceHeader.FromID.ID = FORM_ID;
            request.ServiceHeader.FromID.Name = FORM_NAME;
            request.ServiceHeader.Signature = " ";

            request.PayloadInqReq = new VCB.ESB.DDAcctInfo.v10.PayloadInqReqType();
            request.PayloadInqReq.HeaderForClient = new VCB.ESB.DDAcctInfo.v10.HeaderForClientType();
            request.PayloadInqReq.HeaderForClient.UserID = USER_ID;
            request.PayloadInqReq.HeaderForClient.TellerID = TELLER_ID;
            request.PayloadInqReq.HeaderForClient.BranchNumber = BRANCH_NUMBER;
            request.PayloadInqReq.HeaderForClient.SequenceNumber = GenRandomSequence();
            if (CheckOldAccount(Account))
            {
                request.PayloadInqReq.OldAcctID = new VCB.ESB.DDAcctInfo.v10.AcctIdType();
                request.PayloadInqReq.OldAcctID.AcctNo = Account;
                request.PayloadInqReq.OldAcctID.AcctType = AccountType;
            }
            else
            {
                request.PayloadInqReq.AcctID = new VCB.ESB.DDAcctInfo.v10.AcctIdType();
                request.PayloadInqReq.AcctID.AcctNo = Account;
                request.PayloadInqReq.AcctID.AcctType = AccountType;
            }
            try
            {
                VCB.ESB.DDAcctInfo.v10.DDAcctInfoInqResType response = VCB.ESB.Account.DDAcctInfo_Inquiry_v10(request);
                if (response.ResponseStatus.Status == "0")
                {
                    if (response.PayloadInqRes.AcctInfo != null)
                    {
                        data[0] = 0;
                        data[1] = response.PayloadInqRes.AcctInfo.AcctName.Trim();
                        if (response.PayloadInqRes.Addr != null && response.PayloadInqRes.Addr.Length > 0)
                        {
                            data[2] = response.PayloadInqRes.Addr[0].Trim(); // Customer_Address
                        }
                        else
                        {
                            data[2] = " ";
                        }
                        data[3] = response.PayloadInqRes.SName.Trim(); // Short name?
                        data[4] = SafeConvert.ToInt32(response.PayloadInqRes.CifNo); // CIF number
                        if (response.PayloadInqRes.AcctInfo.OldAcctID != null && response.PayloadInqRes.AcctInfo.OldAcctID.AcctType != null && response.PayloadInqRes.AcctInfo.OldAcctID.AcctType != "")
                        {
                            data[5] = response.PayloadInqRes.AcctInfo.OldAcctID.AcctType;
                            data[37] = response.PayloadInqRes.AcctInfo.OldAcctID.AcctNo;
                        }
                        else
                        {
                            if (response.PayloadInqRes.AcctInfo.AcctID != null && response.PayloadInqRes.AcctInfo.AcctID.AcctType != null)
                            {
                                data[5] = response.PayloadInqRes.AcctInfo.AcctID.AcctType;
                            }
                            else
                            {
                                data[5] = AccountType;
                            }
                        }

                        data[7] = response.PayloadInqRes.CollectBal.Amount; // Collected balance
                        decimal holdAmount = response.PayloadInqRes.HoldAmt.Amount;
                        decimal unusedCreditLn = 0;
                        if (response.PayloadInqRes.ODLimit != null)
                        {
                            unusedCreditLn = response.PayloadInqRes.ODLimit.Amount;
                        }
                        data[8] = response.PayloadInqRes.AcctInfo.AcctBal.Amount;
                        //response.PayloadInqRes.AcctInfo.AcctBal.Amount = availableBalance + holdAmount - unusedCreditLn; // Current_Balance response.PayloadInqRes.AcctInfo.AcctBal.Amount
                        decimal availableBalance = 0;
                        if (response.PayloadInqRes.AcctInfo.AvailBal != null)
                        {
                            availableBalance = SafeConvert.ToDecimal(response.PayloadInqRes.AcctInfo.AvailBal.Amount);
                        }
                        data[6] = availableBalance; // Available Balance
                        if (response.PayloadInqRes.LastDepAmt != null)
                        {
                            data[9] = response.PayloadInqRes.LastDepAmt.Amount; // Amt of last deposit
                        }
                        else
                        {
                            data[9] = " ";
                        }
                        if (response.PayloadInqRes.StmtBal != null)
                        {
                            data[10] = response.PayloadInqRes.StmtBal.Amount; // Previous statement balance
                        }
                        else
                        {
                            data[10] = " ";
                        }
                        data[11] = holdAmount; // Hold amount
                        if (response.PayloadInqRes.AccruedInt != null)
                        {
                            data[12] = response.PayloadInqRes.AccruedInt.Amount; // Accrued interest ACCRUE
                        }
                        else
                        {
                            data[12] = " ";
                        }
                        if (response.PayloadInqRes.LastIntPaid != null)
                        {
                            data[13] = response.PayloadInqRes.LastIntPaid.Amount; // Amt of last int Pd
                        }
                        else
                        {
                            data[13] = " ";
                        }
                        if (response.PayloadInqRes.YTDInt != null)
                        {
                            data[14] = response.PayloadInqRes.YTDInt.Amount; // YTD interest paid
                        }
                        else
                        {
                            data[14] = " ";
                        }
                        data[15] = " "; // Alternate accrued interest ????
                        data[16] = unusedCreditLn; // Unused Credit Ln
                        data[17] = " "; // ATM card
                        data[18] = SafeConvert.ToDecimal(response.PayloadInqRes.IntRate); // Interest Rate
                        data[19] = response.PayloadInqRes.LastActDate; // Date last active 6
                        data[20] = " "; // Date last overdrawn 7 String.Format("{0:0000000}", tmqi1.DTOD7)
                        data[21] = response.PayloadInqRes.AcctInfo.OpenDate; // Date opened 6
                        data[22] = response.PayloadInqRes.LastDepDate; // Date last deposit 7
                        data[23] = response.PayloadInqRes.LastStmtDate; // Date last statement 7
                        data[24] = SafeConvert.ToDecimal(response.PayloadInqRes.VarianceRate); // Rate Variance tmqi1.PVAR
                        data[25] = SafeConvert.ToDecimal(response.PayloadInqRes.FloorRate); // Rate floor tmqi1.PFLOOR
                        data[26] = SafeConvert.ToDecimal(response.PayloadInqRes.CeilingRate); // Rate ceiling tmqi1.PCEIL
                        data[27] = " "; // Signature verification tmqi1.SGCODE
                        if (response.PayloadInqRes.ODInt != null)
                        {
                            data[28] = response.PayloadInqRes.ODInt.Amount; // Accrued O/D interest
                        }
                        data[29] = data[12]; // ??
                        if (response.PayloadInqRes.ProdInfo != null)
                        {
                            data[30] = response.PayloadInqRes.ProdInfo.ProductId; // Deposit type code
                        }
                        data[31] = SafeConvert.SafeTrim(response.PayloadInqRes.CreditAdviceFlag); // Reserve 8
                        data[32] = SafeConvert.SafeTrim(response.PayloadInqRes.AcctInfo.CurCode); // Currency type
                        data[33] = String.Format("{0:0}", response.PayloadInqRes.AcctInfo.AcctStatus); // Status
                        data[34] = SafeConvert.ToInt32(response.PayloadInqRes.AcctInfo.BranchInfo.BranchNo); // Branch number
                        data[35] = " "; // G/L Group Code
                        data[36] = response.PayloadInqRes.AcctInfo.AcctBal.Amount; // Ledger balance
                        data[38] = response.PayloadInqRes.AcctInfo.AcctID.AcctNo;
                    }

                }
                else if (response.ResponseStatus != null && response.ResponseStatus.ErrorDetail != null)
                {
                    data[38] = response.ResponseStatus.ErrorDetail.ErrorCode + "|" + response.ResponseStatus.ErrorDetail.ErrorDescription;
                }
            }
            catch (TimeoutException ex)
            {
                data[38] = "99" + "|" + "TimeOut";
            }
            catch (Exception ex)
            {
                data[38] = "102" + "|" + "Unknown Exception";
            }
            return data;
        }
    }
}
