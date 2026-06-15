using System;

namespace Validation
{
    public static class InfoModifyValidator
    {
        public static ValidateResult ValidateInfoModifyRequest(InfoModifyRequest request)
        {
            if (!GeneralValidator.AuthenticateRequest(request))
                return new ValidateResult(ResponseCode.MALICIOUS_ACCESS, "Malicious Access");
            try
            {
                GeneralValidator.CheckMandatoryField(request.CorrespondentCode, "CorrespondentCode");
                GeneralValidator.CheckMandatoryField(request.TxIdentifier, "TxIdentifier");
                GeneralValidator.CheckMandatoryField(request.CorrespondentRefNumber, "CorrespondentRefNumber");
            }
            catch (MissingFieldException e)
            {
                return new ValidateResult(ResponseCode.MISSING_FIELD, e.Message);
            }
            catch (TemporaryException e)
            {
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            try
            {
                GeneralValidator.CheckCorrespondentCode(request);
                GeneralValidator.CheckTxIdentifier(request);
                GeneralValidator.CheckCorrespondentRefNumber(request.CorrespondentRefNumber);
                GeneralValidator.CheckBeneFirstName(request.BeneFirstName);
                GeneralValidator.CheckBeneMidName(request.BeneMidName);
                GeneralValidator.CheckBeneLastName(request.BeneLastName);
                GeneralValidator.CheckBeneSecondLastName(request.BeneSecondLastName);
                GeneralValidator.CheckBeneAddress1(request.BeneAddress1);
                GeneralValidator.CheckBeneAddress2(request.BeneAddress2);
                GeneralValidator.CheckBeneCity(request.BeneCity);
                GeneralValidator.CheckBeneState(request.BeneState);
                GeneralValidator.CheckBenePostalCode(request.BenePostalCode);
                GeneralValidator.CheckBenePhone(request.BenePhone);
                GeneralValidator.CheckBeneIdentificationNumber(request.BeneIdentificationNumber);
                GeneralValidator.CheckAccountNumber(request.AccountNumber, UTPaymentType.CREDIT_OUTSIDE_VN);
                GeneralValidator.CheckAccountType(request.AccountType);
                GeneralValidator.CheckPayingAgentBranchCode(request.PayingAgentBranchCode);
            }
            catch (FieldFormatException e)
            {
                return new ValidateResult(ResponseCode.FIELD_FORMAT_ERROR, e.Message);
            }
            catch (FieldValueException e)
            {
                return new ValidateResult(ResponseCode.FIELD_VALUE_ERROR, e.Message);
            }
            catch (TemporaryException e)
            {
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            try
            {
                DataValidator.CheckModifyTx(request);
            }
            catch (TransactionNotExistException e)
            {
                return new ValidateResult(ResponseCode.TRANSACTION_NOT_FOUND, e.Message);
            }
            catch (TransactionCancelledException e)
            {
                return new ValidateResult(ResponseCode.INVALID_OPERATION, e.Message);
            }
            catch (TransactionPaidException e)
            {
                return new ValidateResult(ResponseCode.INVALID_OPERATION, e.Message);
            }
            catch (TransactionLockedException e)
            {
                return new ValidateResult(ResponseCode.INVALID_OPERATION, e.Message);
            }
            catch (TemporaryException e)
            {
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            return new ValidateResult(ResponseCode.SUCCESSFUL, "Validation successful!");
        }
    }
}
