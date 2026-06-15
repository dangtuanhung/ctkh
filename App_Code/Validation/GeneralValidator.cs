using System;
using System.Configuration;
using System.Text.RegularExpressions;
using log4net;

namespace Validation
{
    public static class GeneralValidator
    {
        private const decimal MAX_AMOUNT = 999999999999M;
        private const decimal MAX_AMOUNT_UNITELLER = 5000M;
        private const decimal MAX_AMOUNT_XOOM = 999999999999M;
        private const decimal MAX_OVERRATE = 0.01M;
        private const decimal MAX_AMOUNT_BPR = 10000;
        private const decimal MAX_AMOUNT_TFW = 10000;

        public const int SOURCE_VCB = 0;
        public const int SOURCE_UNITELLER = 1;
        public const int SOURCE_TNMONEX = 2;
        public const int SOURCE_XOOM = 3;
        public const int SOURCE_MONEYPOLO = 4;
        public const int SOURCE_PAY2HOME = 5;
        public const int SOURCE_UNIDOS = 6;
        public const int SOURCE_VCBR = 7;
        public const int SOURCE_BPR = 9;
        public const int SOURCE_TFW = 10;

        private static ILog logRoot = LogManager.GetLogger("root");
        public static bool AuthenticateRequest(UTRequest request)
        {
            if (request == null) return false;
            if (String.IsNullOrEmpty(request.MachineId) || String.IsNullOrEmpty(request.MachinePassword)) return false;
            switch (request.MachineId)
            {
                case "VCB": return request.MachinePassword == "vcb@135246";
                case "UTMachine1": return request.MachinePassword == "KjP8p5e4$8e486nR";
                case "TNMachine1": return request.MachinePassword == "@upRUw7-bR3JeX#r";
                case "XMachine0": return request.MachinePassword == "vcb@135246";
                case "XMachine1": return request.MachinePassword == "6nTzawXrD%&#Fe*-";
                case "UDMachine1": return request.MachinePassword == "K9u6tzE=Uj_sdpQ7";
                case "MPMachine1": return request.MachinePassword == "E1$AWNLkllhxRjV5";
                case "PHMachine1": return request.MachinePassword == "m5tQ%8dLMZnrT7G*";
                case "VCBRMachine1": return request.MachinePassword == "vcBr$@EBddm**Mj";
                case "VCBMMachine1": return request.MachinePassword == "VcBM$^(kkkDpo0werP$$";
                //prod
                //case "BPRMachine1": return request.MachinePassword == "BpR%$94bcjDllVss@%^";
                //test
                case "BPRMachine": return request.MachinePassword == "MtBpR$#nhntVCb==***";
                case "TFWMachine": return request.MachinePassword == "MYuvnDH2r$#2IZP5FNKQw@#";
                default: return false;
            }
        }

        public static void CheckMandatoryField(string fieldValue, string fieldName)
        {
            if (String.IsNullOrEmpty(fieldValue))
            {
                Exception e = new MissingFieldException(fieldName);

                Logger.LogException(e);

                throw e;
            }
        }

        public static void CheckFieldMaxLength(string fieldValue, string fieldName, int maxLength)
        {
            if (!String.IsNullOrEmpty(fieldValue) && fieldValue.Length > maxLength)
            {
                Exception e = new FieldFormatException(fieldName);

                Logger.LogException(e);

                throw e;
            }
        }

        public static void FieldValueException(string detail)
        {
            Exception e = new FieldValueException(detail);

            Logger.LogException(e);

            throw e;
        }

        public static void CheckCorrespondentCode(UTRequest request)
        {
            if (request == null) return;
            string correspondentCode = request.CorrespondentCode;
            if (correspondentCode != "UniTeller" && correspondentCode != "TNMonex" &&
                correspondentCode != "Xoom" && correspondentCode != "Unidos" &&
                correspondentCode != "MoneyPolo" && correspondentCode != "Pay2Home" && 
                correspondentCode != "VCBR" && correspondentCode != "BPR" 
                && correspondentCode != "BPRemit" && correspondentCode != "TFW" 
                && correspondentCode != "TransferWise")
                FieldValueException("CorrespondentCode");
            if (request.IsUniTeller() && correspondentCode != "UniTeller")
                FieldValueException("CorrespondentCode");
            if (request.IsTNMonex() && correspondentCode != "TNMonex")
                FieldValueException("CorrespondentCode");
            if (request.IsXoom() && correspondentCode != "Xoom")
                FieldValueException("CorrespondentCode");
            if (request.IsMoneyPolo() && correspondentCode != "MoneyPolo")
                FieldValueException("CorrespondentCode");
            if (request.IsPay2Home() && correspondentCode != "Pay2Home")
                FieldValueException("CorrespondentCode");
            if (request.IsUnidos() && correspondentCode != "Unidos")
                FieldValueException("CorrespondentCode");
            if (request.IsVCBR() && correspondentCode != "VCBR")
                FieldValueException("CorrespondentCode");
            if (request.IsVCBM() && correspondentCode != "VCBM")
                FieldValueException("CorrespondentCode");
            if (request.IsBPR() && correspondentCode != "BPR" 
                && correspondentCode != "BPRemit")
                FieldValueException("CorrespondentCode");
            if (request.IsTFW() && correspondentCode != "TFW"
                && correspondentCode != "TransferWise")
                FieldValueException("CorrespondentCode");
        }

        public static void CheckTxIdentifier(UTTxRequest request)
        {
            string txIdentifier = request.TxIdentifier;
            CheckFieldMaxLength(txIdentifier, "TxIdentifier", 20);
            if (request.IsUniTeller() && !txIdentifier.StartsWith("5"))
                FieldValueException("TxIdentifier");
            if (request.IsTNMonex() && !txIdentifier.StartsWith("TN"))
                FieldValueException("TxIdentifier");
            if (request.IsXoom() && !txIdentifier.StartsWith("X"))
                FieldValueException("TxIdentifier");
            if (request.IsMoneyPolo() && !txIdentifier.StartsWith("MP"))
                FieldValueException("TxIdentifier");
            if (request.IsPay2Home() && !txIdentifier.StartsWith("PH"))
                FieldValueException("TxIdentifier");
            if (request.IsUnidos() && !txIdentifier.StartsWith("U"))
                FieldValueException("TxIdentifier");
            //if (request.IsVCBR() && !txIdentifier.StartsWith("VCBR"))
            //    FieldValueException("TxIdentifier");
            if (request.IsVCBM() && !txIdentifier.StartsWith("VCBM"))
                FieldValueException("TxIdentifier");
            if (request.IsBPR() && !txIdentifier.StartsWith("BPR"))
                FieldValueException("TxIdentifier");
            if (request.IsTFW() && !txIdentifier.StartsWith("TFW"))
                FieldValueException("TxIdentifier");
        }

        public static void CheckCorrespondentRefNumber(string correspondentRefNumber)
        {
            CheckFieldMaxLength(correspondentRefNumber, "CorrespondentRefNumber", 20);
        }

        public static void CheckOriginalAmount(string originalAmount)
        {
            decimal originalAmountDecimal = SafeConvert.ToDecimal(originalAmount);
            if (originalAmountDecimal <= 0 || originalAmountDecimal > MAX_AMOUNT)
                FieldValueException("OriginalAmount");
        }

        public static void CheckOriginalAmount(int sourceId, string originalAmount)
        {
            decimal originalAmountDecimal = SafeConvert.ToDecimal(originalAmount);
            if (originalAmountDecimal <= 0)
            {
                FieldValueException("OriginalAmount");
            }

            if (sourceId == SOURCE_UNITELLER)
            {
                if (originalAmountDecimal > MAX_AMOUNT_UNITELLER)
                {
                    FieldValueException("OriginalAmount");
                }
            }
            else if(sourceId == SOURCE_XOOM)
            {
                if (originalAmountDecimal > MAX_AMOUNT_XOOM)
                {
                    FieldValueException("OriginalAmount");
                }
            }
            else if (sourceId == SOURCE_BPR)
            {
                if (originalAmountDecimal > MAX_AMOUNT_BPR)
                {
                    FieldValueException("OriginalAmount");
                }
            }
            else if (sourceId == SOURCE_TFW)
            {
                if (originalAmountDecimal > MAX_AMOUNT_TFW)
                {
                    FieldValueException("OriginalAmount");
                }
            }
            else
            {
                if (originalAmountDecimal > MAX_AMOUNT)
                {
                    FieldValueException("OriginalAmount");
                }
            }
        }

        public static void CheckOriginalCurrency(CreateTxRequest request)
        {
            string originalCurrency = request.OriginalCurrency;
            if (request.IsXoom())
            {
                if (originalCurrency != "VND" && originalCurrency != "USD")
                    FieldValueException("OriginalCurrency");
            }
            else if (request.IsMoneyPolo() || request.IsBPR() || request.IsTFW())
            {
                if (originalCurrency != "VND" && originalCurrency != "USD" && originalCurrency != "EUR")
                    FieldValueException("OriginalCurrency");
            }
            else if (request.IsVCBR())
            {
                if (originalCurrency != "VND" && originalCurrency != "USD"
                    && originalCurrency != "EUR" && originalCurrency != "JPY")
                    FieldValueException("OriginalCurrency");
            }
            else
            {
                if (originalCurrency != "USD")
                    FieldValueException("OriginalCurrency");
            }
        }

        public static void CheckPaymentAmount(string paymentAmount)
        {
            decimal paymentAmountDecimal = SafeConvert.ToDecimal(paymentAmount);
            if (paymentAmountDecimal <= 0 || paymentAmountDecimal > MAX_AMOUNT)
                throw new FieldValueException("PaymentAmount");
        }

        public static void CheckPaymentCurrency(CreateTxRequest request)
        {
            if (request == null) return;
            string paymentCurrency = request.PaymentCurrency;

            string originalCurrency = request.OriginalCurrency;
            if (request.IsXoom())
            {
                if ((paymentCurrency != "VND" && paymentCurrency != "USD") || originalCurrency != paymentCurrency)
                    FieldValueException("PaymentCurrency");
                string paymentType = request.PaymentType;
                if (paymentType == UTPaymentType.CREDIT_IBPS ||
                    paymentType == UTPaymentType.CREDIT_SML)
                {
                    if (paymentCurrency != "VND")
                        FieldValueException("PaymentCurrency");
                }
            }
            else if (request.IsMoneyPolo())
            {
                if (originalCurrency != paymentCurrency && paymentCurrency != "VND")
                    FieldValueException("PaymentCurrency");
            }
            else if (request.IsVCBR())
            {
                if (originalCurrency != paymentCurrency && paymentCurrency != "VND" 
                    && paymentCurrency != "EUR" && paymentCurrency != "USD")
                    FieldValueException("PaymentCurrency");
            }
            else if (request.IsBPR())
            {
                if (originalCurrency != paymentCurrency && paymentCurrency != "VND"
                    && paymentCurrency != "EUR" && paymentCurrency != "USD")
                    FieldValueException("PaymentCurrency");
            }
            else if (request.IsTFW())
            {
                if (originalCurrency != paymentCurrency && paymentCurrency != "VND"
                    && paymentCurrency != "EUR" && paymentCurrency != "USD")
                    FieldValueException("PaymentCurrency");
            }
            else
            {
                if (paymentCurrency != "VND" && paymentCurrency != "USD")
                    FieldValueException("PaymentCurrency");
            }
        }

        public static void CheckPaymentCountry(string paymentCountry)
        {
            if (!String.IsNullOrEmpty(paymentCountry) && paymentCountry.Length != 2)
                throw new FieldFormatException("PaymentCountry");
        }

        public static void CheckPaymentType(string paymentType)
        {
            if (!String.IsNullOrEmpty(paymentType) &&
                paymentType != UTPaymentType.CASH &&
                paymentType != UTPaymentType.DIRECTED_CASH &&
                paymentType != UTPaymentType.CREDIT_VCB_ACCOUNT &&
                paymentType != UTPaymentType.DELIVERY &&
                paymentType != UTPaymentType.CREDIT_IBPS &&
                paymentType != UTPaymentType.CREDIT_SML &&
                paymentType != UTPaymentType.CREDIT_OUTSIDE_VN)
                throw new FieldValueException("PaymentType");
        }

        public static void CheckPaymentLocation(string paymentLocation)
        {
            CheckFieldMaxLength(paymentLocation, "PaymentLocation", 16);
        }

        public static void CheckAccountNumber(string accountNumber, string paymentType)
        {
            Regex regex = null;
            if (paymentType == UTPaymentType.CREDIT_VCB_ACCOUNT)
                regex = new Regex("^[0-9]{1,15}$");
            else if (paymentType == UTPaymentType.CREDIT_OUTSIDE_VN)
                regex = new Regex("^[0-9A-Za-z]{1,30}$");
            if (regex == null) return;
            if (!String.IsNullOrEmpty(accountNumber) && !regex.IsMatch(accountNumber))
                throw new FieldFormatException("AccountNumber");
        }

        public static void CheckAccountType(string accountType)
        {
            CheckFieldMaxLength(accountType, "AccountType", 30);
        }

        public static void CheckPayingAgentBranchCode(string payingAgentBranchCode)
        {
            CheckFieldMaxLength(payingAgentBranchCode, "PayingAgentBranchCode", 16);
        }

        public static void CheckContent(string content)
        {
            CheckFieldMaxLength(content, "Content", 256);
        }

        public static void CheckBeneFirstName(string beneFirstName)
        {
            CheckFieldMaxLength(beneFirstName, "BeneFirstName", 30);
        }

        public static void CheckBeneMidName(string beneMidName)
        {
            CheckFieldMaxLength(beneMidName, "BeneMidName", 30);
        }

        public static void CheckBeneLastName(string beneLastName)
        {
            CheckFieldMaxLength(beneLastName, "BeneLastName", 30);
        }

        public static void CheckBeneSecondLastName(string beneSecondLastName)
        {
            CheckFieldMaxLength(beneSecondLastName, "BeneSecondLastName", 30);
        }

        public static void CheckBeneAddress1(string beneAddress1)
        {
            CheckFieldMaxLength(beneAddress1, "BeneAddress1", 60);
        }

        public static void CheckBeneAddress2(string beneAddress2)
        {
            CheckFieldMaxLength(beneAddress2, "BeneAddress2", 60);
        }

        public static void CheckBeneCity(string beneCity)
        {
            CheckFieldMaxLength(beneCity, "BeneCity", 60);
        }

        public static void CheckBeneState(string beneState)
        {
            CheckFieldMaxLength(beneState, "BeneState", 60);
        }

        public static void CheckBeneCountry(string beneCountry)
        {
            if (!String.IsNullOrEmpty(beneCountry) && beneCountry.Length != 2)
                throw new FieldFormatException("BeneCountry");
        }

        public static void CheckBenePostalCode(string benePostalCode)
        {
            CheckFieldMaxLength(benePostalCode, "BenePostalCode", 20);
        }

        public static void CheckBenePhone(string benePhone)
        {
            CheckFieldMaxLength(benePhone, "BenePhone", 30);
        }

        public static void CheckBeneIdentificationNumber(string beneIdentificationNumber)
        {
            CheckFieldMaxLength(beneIdentificationNumber, "BeneIdentificationNumber", 30);
        }

        public static void CheckBeneBankCode(string beneBankCode)
        {
            CheckFieldMaxLength(beneBankCode, "BeneBankCode", 20);
        }

        public static void CheckBeneBankName(string beneBankName)
        {
            CheckFieldMaxLength(beneBankName, "BeneBankName", 100);
        }

        public static void CheckSenderFirstName(string senderFirstName)
        {
            CheckFieldMaxLength(senderFirstName, "SenderFirstName", 30);
        }

        public static void CheckSenderMidName(string senderMidName)
        {
            CheckFieldMaxLength(senderMidName, "SenderMidName", 30);
        }

        public static void CheckSenderLastName(string senderLastName)
        {
            CheckFieldMaxLength(senderLastName, "SenderLastName", 30);
        }

        public static void CheckSenderSecondLastName(string senderSecondLastName)
        {
            CheckFieldMaxLength(senderSecondLastName, "SenderSecondLastName", 30);
        }

        public static void CheckProcessingDateLocal(string processingDateLocal)
        {
            DateTime processingDateLocalDate = SafeConvert.ParseMMDDYYYYHH24MISS(processingDateLocal);
            if (processingDateLocalDate == DateTime.MinValue)
                throw new FieldFormatException("ProcessingDateLocal");
        }

        public static void CheckCancellationFee(string cancellationFee)
        {
            decimal cancellationFeeDecimal = SafeConvert.ToDecimal(cancellationFee, -1);
            if (cancellationFeeDecimal < 0 || cancellationFeeDecimal > 999999999999M)
                throw new FieldValueException("CancellationFee");
        }

        public static void CheckNotificationCount(string notificationCount)
        {
            int notificationCountInt = SafeConvert.ToInt32(notificationCount);
            if (notificationCountInt < 0 || notificationCountInt > 20)
                throw new FieldValueException("NotificationCount");
        }

        public static void CheckNotificationRefNumber(string notificationRefNumber)
        {
            CheckFieldMaxLength(notificationRefNumber, "NotificationRefNumber", 20);
        }

        public static bool CheckExchangeRate(CreateTxRequest request)
        {
            if (request == null) return false;
            if (request.OriginalCurrency == request.PaymentCurrency)
            {
                if (request.OriginalAmount != request.PaymentAmount)
                    throw new FieldValueException("PaymentAmount");
                return true;
            }
            // OriginalCurrency != PaymentCurrency
            decimal originalRate = GetExchangeRate(request.OriginalCurrency);
            decimal paymentRate = GetExchangeRate(request.PaymentCurrency);
            decimal originalAmount = SafeConvert.ToDecimal(request.OriginalAmount);
            decimal originalAmountVND = originalAmount * originalRate;
            decimal paymentAmount = SafeConvert.ToDecimal(request.PaymentAmount);
            decimal paymentAmountVND = paymentAmount * paymentRate;
            if (paymentAmountVND < originalAmountVND * 0.90M || paymentAmountVND > originalAmountVND * 1.10M)
                throw new FieldValueException("PaymentAmount");
            return paymentAmountVND <= originalAmountVND * (1 + MAX_OVERRATE);
        }

        private static decimal GetExchangeRate(string currency)
        {
            if (currency == "VND") return 1;

            string EsbURL = ConfigurationManager.AppSettings["VCB.ESB.Url"];

            //WebConfigurationManager.AppSettings["VCB.ESB.Url"];

            //WebConfigurationManager.AppSettings["VCB.ESB.Username"];

            //WebConfigurationManager.AppSettings["VCB.ESB.Password"];

            try
            {
                logRoot.Info("Send request get RATE ==>" + currency + " ==>>" + DateTime.Now);

                decimal[] lstRate = EsbUtil.ExchangeRate_Inquiry(currency);

                //WebReference.IBS ibs = new WebReference.IBS();
                //return ibs.GetExrate(currency, 68);
                return lstRate[1];
            }
            catch (Exception e)
            {
                logRoot.Error("GetExchangeRate ==>", e);
                throw new TemporaryException(e.Message);
            }
        }
    }
}
