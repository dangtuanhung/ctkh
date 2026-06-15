using System;
using log4net;
using log4net.Core;
namespace Validation
{
    public static class CancelTxValidator
    {
        private static ILog logRoot = LogManager.GetLogger("root");
        public static ValidateResult ValidateCancelTxRequest(CancelTxRequest request)
        {
            if (!GeneralValidator.AuthenticateRequest(request))
                return new ValidateResult(ResponseCode.MALICIOUS_ACCESS, "Malicious Access");
            try
            {
                GeneralValidator.CheckMandatoryField(request.CorrespondentCode, "CorrespondentCode");
                GeneralValidator.CheckMandatoryField(request.TxIdentifier, "TxIdentifier");
                GeneralValidator.CheckMandatoryField(request.CorrespondentRefNumber, "CorrespondentRefNumber");
                GeneralValidator.CheckMandatoryField(request.ProcessingDateLocal, "ProcessingDateLocal");
                GeneralValidator.CheckMandatoryField(request.CancellationFee, "CancellationFee");
            }
            catch (MissingFieldException e)
            {
                return new ValidateResult(ResponseCode.MISSING_FIELD, e.Message);
            }
            catch (TemporaryException e)
            {
                logRoot.Info("ValidateCancelTxRequest ===> TemporaryException ****    " + e.Message);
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
                GeneralValidator.CheckProcessingDateLocal(request.ProcessingDateLocal);
                GeneralValidator.CheckCancellationFee(request.CancellationFee);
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
                logRoot.Info("ValidateCancelTxRequest ===> TemporaryException ****    " + e.Message);
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            try
            {
                DataValidator.CheckCancelTx(request);
            }
            catch (TransactionNotExistException e)
            {
                return new ValidateResult(ResponseCode.TRANSACTION_NOT_FOUND, e.Message);
            }
            catch (TransactionCancelledException e)
            {
                return new ValidateResult(ResponseCode.TRANSACTION_CANCELLED, e.Message);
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
                logRoot.Info("ValidateCancelTxRequest ===> TemporaryException ****    " + e.Message);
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
