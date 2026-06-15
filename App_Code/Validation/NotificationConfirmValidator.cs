using System;

namespace Validation
{
    public static class NotificationConfirmValidator
    {
        public static ValidateResult ValidateNotificationConfirmRequest(NotificationConfirmRequest request)
        {
            if (!GeneralValidator.AuthenticateRequest(request))
                return new ValidateResult(ResponseCode.MALICIOUS_ACCESS, "Malicious Access");
            try
            {
                GeneralValidator.CheckMandatoryField(request.CorrespondentCode, "CorrespondentCode");
                GeneralValidator.CheckMandatoryField(request.TxIdentifier, "TxIdentifier");
                GeneralValidator.CheckMandatoryField(request.CorrespondentRefNumber, "CorrespondentRefNumber");
                GeneralValidator.CheckMandatoryField(request.NotificationRefNumber, "NotificationRefNumber");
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
                GeneralValidator.CheckNotificationRefNumber(request.NotificationRefNumber);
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
                DataValidator.CheckNotificationConfirm(request);
            }
            catch (NotificationNotFoundException e)
            {
                return new ValidateResult(ResponseCode.NOTIFICATION_REF_NOT_FOUND, e.Message);
            }
            catch (NotificationConfirmedException e)
            {
                return new ValidateResult(ResponseCode.TRANSACTION_CONFIRMED, e.Message);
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
