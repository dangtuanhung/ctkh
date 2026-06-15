using System;
using log4net;
using log4net.Core;
namespace Validation
{   
    public static class NotificationValidator
    {
        private static ILog logRoot = LogManager.GetLogger("root");
        public static ValidateResult ValidateNotificationRequest(NotificationRequest request)
        {
            if (!GeneralValidator.AuthenticateRequest(request))
                return new ValidateResult(ResponseCode.MALICIOUS_ACCESS, "Malicious Access");
            try
            {
                GeneralValidator.CheckMandatoryField(request.CorrespondentCode, "CorrespondentCode");
                GeneralValidator.CheckMandatoryField(request.NotificationCount, "NotificationCount");
            }
            catch (MissingFieldException e)
            {
                return new ValidateResult(ResponseCode.MISSING_FIELD, e.Message);
            }
            catch (TemporaryException e)
            {
                logRoot.Info("ValidateNotificationRequest ===> TemporaryException ****    " + e.Message);
                return new ValidateResult(ResponseCode.NETWORK_PROBLEM, e.Message);
            }
            catch (Exception e)
            {
                return new ValidateResult(ResponseCode.SYSTEM_FAILURE, e.Message);
            }
            try
            {
                GeneralValidator.CheckCorrespondentCode(request);
                GeneralValidator.CheckNotificationCount(request.NotificationCount);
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
                logRoot.Info("ValidateNotificationRequest ===> TemporaryException ****    " + e.Message);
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
