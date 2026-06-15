using System;
using System.Configuration;
using System.Text.RegularExpressions;
using log4net;
using log4net.Core;

namespace Validation
{
    public static class AccountValidator
    {
        public static ValidateResult ValidateAccount(ValidateAccountRequest request)
        {
            WebReference.IBS ibs = new WebReference.IBS();
            try
            {
                string EsbURL = ConfigurationManager.AppSettings["VCB.ESB.Url"];

                //object[] accountDetails = ibs.GetDDAccountDetail(request.AccountNumber);

                Logger.LogMessage("DDAcctInfoInquiry", "|AccountNumber=" + request.AccountNumber);

                object[] accountDetails = EsbUtil.DDAcctInfoInquiry(request.AccountNumber, "D");

                int indexOutputLeng = accountDetails.Length - 1;

                Logger.LogMessage("Resp indexOutputLeng: ", "=" + indexOutputLeng);

                for (int i = 0; i < indexOutputLeng; ++i)
                {
                    if (accountDetails[i] != null)
                    {
                        Logger.LogMessage("Resp field " + i, accountDetails[i].ToString());
                    }
                }


                if (accountDetails[indexOutputLeng] == null || accountDetails[indexOutputLeng].ToString().StartsWith("99|")
                    || accountDetails[indexOutputLeng].ToString().StartsWith("102|"))
                {
                    return new ValidateResult(9, "Temporary system failure, try again!");
                }
                else
                {
                    //032|INVALID ACCOUNT NUMBER
                    if (accountDetails[indexOutputLeng].ToString().StartsWith("100|")
                        || accountDetails[indexOutputLeng].ToString().StartsWith("200|")
                        || accountDetails[indexOutputLeng].ToString().StartsWith("032|"))
                    {
                        return new ValidateResult(1, "Account not found!");
                    }
                }

                if (accountDetails == null || accountDetails.Length < 37 || !accountDetails[0].Equals(0))
                    return new ValidateResult(1, "Account not found!");
                // Check account status
                string status = SafeConvert.ToString(accountDetails[33]);
                if (status != "1" && status != "4")
                    return new ValidateResult(2, "Account inactive!");
                // Check account currency
                string currency = SafeConvert.ToString(accountDetails[32]);
                if (currency != request.PaymentCurrency)
                    return new ValidateResult(3, "Currency doesn't match!");
                // Check name
                string accountName = SafeConvert.ToString(accountDetails[1]);
                if (accountName == null)
                    return new ValidateResult(4, "Name doesn't match!");
                string accountNameSorted = ResortName(VNConverter.Convert(accountName));
                string requestName = String.Format("{0} {1} {2} {3}", request.BeneLastName, request.BeneMidName, request.BeneSecondLastName, request.BeneFirstName);
                string requestNameSorted = ResortName(VNConverter.Convert(requestName));
                if (accountNameSorted != requestNameSorted)
                    return new ValidateResult(4, "Name doesn't match!");
                // Check joint account
                bool jointAccount = IsJointAccount(ibs, request.AccountNumber);
                if (jointAccount)
                    return new ValidateResult(5, "Joint account!");
                // Check age
                int cif = SafeConvert.ToInt32(accountDetails[4]);
                object[] cfmastData = ibs.GetCfmast1Data(cif);
                DateTime dob = SafeConvert.ToDateTime(cfmastData[7]);
                DateTime date18 = dob.AddYears(18);
                if (DateTime.Now.CompareTo(date18) < 0)
                    return new ValidateResult(6, "Underage!");
                return new ValidateResult(0, "Validation successful!");
            }
            catch (Exception e)
            {
                Logger.LogException(e, "DDAcctInfoInquiry |AccountNumber=" + request.AccountNumber);

                return new ValidateResult(9, "Temporary system failure, try again!");
            }
        }

        private static string ResortName(string name)
        {
            if (name == null) return null;
            string[] array = name.ToUpper().Split(' ');
            Array.Sort(array);
            string s = String.Join(" ", array);
            // Remove double space
            s = Regex.Replace(s, " {2,}", " ");
            // Remove leading & trailing space
            s = Regex.Replace(s, "(^ | $)", String.Empty);
            return s;
        }

        private static bool IsJointAccount(WebReference.IBS ibs, string account)
        {
            string result = ibs.CheckJoinAccount(account);
            return result != "TRUE|FALSE";
        }
    }
}
