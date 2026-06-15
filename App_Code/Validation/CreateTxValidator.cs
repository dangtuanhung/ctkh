using System;
using log4net;
using log4net.Core;

namespace Validation
{
    public static class CreateTxValidator
    {
        private static ILog logRoot = LogManager.GetLogger("root");
        public static ValidateResult ValidateCreateTxRequest(CreateTxRequest request)
        {
            bool validExrate = true;
            if (!GeneralValidator.AuthenticateRequest(request))
                return new ValidateResult(ResponseCode.MALICIOUS_ACCESS, "Malicious Access");
            
			try
            {
                GeneralValidator.CheckMandatoryField(request.CorrespondentCode, "CorrespondentCode");
                GeneralValidator.CheckMandatoryField(request.TxIdentifier, "TxIdentifier");
                GeneralValidator.CheckMandatoryField(request.CorrespondentRefNumber, "CorrespondentRefNumber");
                GeneralValidator.CheckMandatoryField(request.OriginalAmount, "OriginalAmount");
                GeneralValidator.CheckMandatoryField(request.OriginalCurrency, "OriginalCurrency");
                GeneralValidator.CheckMandatoryField(request.PaymentAmount, "PaymentAmount");
                GeneralValidator.CheckMandatoryField(request.PaymentCurrency, "PaymentCurrency");
                GeneralValidator.CheckMandatoryField(request.PaymentCountry, "PaymentCountry");
                GeneralValidator.CheckMandatoryField(request.PaymentType, "PaymentType");
                GeneralValidator.CheckMandatoryField(request.PaymentLocation, "PaymentLocation");
                if (request.PaymentType == UTPaymentType.CREDIT_VCB_ACCOUNT ||
                    request.PaymentType == UTPaymentType.CREDIT_OUTSIDE_VN)
                    GeneralValidator.CheckMandatoryField(request.AccountNumber, "AccountNumber");
                GeneralValidator.CheckMandatoryField(request.BeneFirstName, "BeneFirstName");
                GeneralValidator.CheckMandatoryField(request.BeneLastName, "BeneLastName");
                GeneralValidator.CheckMandatoryField(request.BeneAddress1, "BeneAddress1");
                GeneralValidator.CheckMandatoryField(request.BeneCity, "BeneCity");
                //GeneralValidator.CheckMandatoryField(request.BeneState, "BeneState");
                GeneralValidator.CheckMandatoryField(request.BeneCountry, "BeneCountry");
                //GeneralValidator.CheckMandatoryField(request.BenePostalCode, "BenePostalCode");
                GeneralValidator.CheckMandatoryField(request.BenePhone, "BenePhone");
                if (request.PaymentType == UTPaymentType.CREDIT_OUTSIDE_VN)
                    GeneralValidator.CheckMandatoryField(request.BeneBankName, "BeneBankName");
                GeneralValidator.CheckMandatoryField(request.SenderFirstName, "SenderFirstName");
                GeneralValidator.CheckMandatoryField(request.SenderLastName, "SenderLastName");
                if (request.IsTNMonex())
                    GeneralValidator.CheckMandatoryField(request.Signature, "Signature");
            }
            catch (MissingFieldException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> MissingFieldException ****    " + e.Message);
                return new ValidateResult(ResponseCode.MISSING_FIELD, e.Message);
            }
            catch (TemporaryException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> TemporaryException ****    " + e.Message);
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> Exception ****    " + e.Message);
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            try
            {
                //log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
                //Log log = new Log();

                //Log.For( "" ).Info("Hello from BusinessClass");

                GeneralValidator.CheckCorrespondentCode(request);
                GeneralValidator.CheckTxIdentifier(request);
                GeneralValidator.CheckCorrespondentRefNumber(request.CorrespondentRefNumber);
                //GeneralValidator.CheckOriginalAmount(request.OriginalAmount);
                GeneralValidator.CheckOriginalAmount(request.GetTxSource(), request.OriginalAmount);
                GeneralValidator.CheckOriginalCurrency(request);
                GeneralValidator.CheckPaymentAmount(request.PaymentAmount);
                GeneralValidator.CheckPaymentCurrency(request);
                GeneralValidator.CheckPaymentCountry(request.PaymentCountry);
                GeneralValidator.CheckPaymentType(request.PaymentType);
                GeneralValidator.CheckPaymentLocation(request.PaymentLocation);
                GeneralValidator.CheckAccountNumber(request.AccountNumber, request.PaymentType);
                GeneralValidator.CheckAccountType(request.AccountType);
                GeneralValidator.CheckPayingAgentBranchCode(request.PayingAgentBranchCode);
                GeneralValidator.CheckContent(request.Content);
                GeneralValidator.CheckBeneFirstName(request.BeneFirstName);
                GeneralValidator.CheckBeneMidName(request.BeneMidName);
                GeneralValidator.CheckBeneLastName(request.BeneLastName);
                GeneralValidator.CheckBeneSecondLastName(request.BeneSecondLastName);
                GeneralValidator.CheckBeneAddress1(request.BeneAddress1);
                GeneralValidator.CheckBeneAddress2(request.BeneAddress2);
                GeneralValidator.CheckBeneCity(request.BeneCity);
                GeneralValidator.CheckBeneState(request.BeneState);
                GeneralValidator.CheckBeneCountry(request.BeneCountry);
                GeneralValidator.CheckBenePostalCode(request.BenePostalCode);
                GeneralValidator.CheckBenePhone(request.BenePhone);
                GeneralValidator.CheckBeneIdentificationNumber(request.BeneIdentificationNumber);
                GeneralValidator.CheckBeneFirstName(request.Bene2FirstName);
                GeneralValidator.CheckBeneMidName(request.Bene2MidName);
                GeneralValidator.CheckBeneLastName(request.Bene2LastName);
                GeneralValidator.CheckBenePhone(request.Bene2Phone);
                GeneralValidator.CheckBeneSecondLastName(request.Bene2SecondLastName);
                GeneralValidator.CheckSenderFirstName(request.SenderFirstName);
                GeneralValidator.CheckSenderMidName(request.SenderMidName);
                GeneralValidator.CheckSenderLastName(request.SenderLastName);
                GeneralValidator.CheckSenderSecondLastName(request.SenderSecondLastName);
                logRoot.Info("Processing ===> get Rate");
                validExrate = GeneralValidator.CheckExchangeRate(request);
                if (request.IsTNMonex() || request.IsXoom() || request.IsMoneyPolo() 
                    || request.IsPay2Home() || request.IsUnidos() || 
                    request.IsVCBR() || request.IsVCBM() || request.IsBPR()) {

                    //logRoot.Info("Processing ===> CheckSignature");
                    SignatureValidator.CheckSignature(request);
                }
            }
            catch (FieldFormatException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> FieldFormatException ****    " + e.Message);
                return new ValidateResult(ResponseCode.FIELD_FORMAT_ERROR, e.Message);
            }
            catch (FieldValueException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> FieldValueException ****    " + e.Message);
                return new ValidateResult(ResponseCode.FIELD_VALUE_ERROR, e.Message);
            }
            catch (TemporaryException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> TemporaryException ****    " + e.Message);
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (SignatureException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> SignatureException ****    " + e.Message);
                return new ValidateResult(ResponseCode.AUTHENTICAION_FAILURE, e.Message);
            }
            catch (Exception e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> Exception ****    " + e.Message);
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            try
            {
                DataValidator.CheckDuplicateTx(request);
            }
            catch (TransactionExistException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> TransactionExistException ****    " + e.Message);
                return new ValidateResult(ResponseCode.TRANSACTION_EXISTED, e.Message);
            }
            catch (TemporaryException e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> TemporaryException ****    " + e.Message);
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                logRoot.Info("ValidateCreateTxRequest ===> Exception ****    " + e.Message);
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            return new ValidateResult(ResponseCode.SUCCESSFUL, "Validation successful!", validExrate);
        }
    }
}
