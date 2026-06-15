using System;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;

using Validation;

[WebService(Namespace = "http://www.vietcombank.com.vn/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Service : System.Web.Services.WebService
{
    public Service()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod, TraceExtension]
    public CreateTxResponse UTNetCreateTx(CreateTxRequest request)
    {
        CreateTxResponse response = new CreateTxResponse();
        ValidateResult validateResult = CreateTxValidator.ValidateCreateTxRequest(request);
        if (!validateResult.Success)
        {
            response.ResponseCode = String.Format("{0:d8}", validateResult.Code);
            response.ResponseString = validateResult.Message;
            return response;
        }
        string concatData = SignatureValidator.ConcatRequest(request);
        ValidateResult signResult = SignatureValidator.ValidateSignature(request);

        UpdateResult result = TransactionManager.InsertCreateTxRequest(request, validateResult.ValidExrate);
        response.ResponseCode = String.Format("{0:d8}", result.Success ? ResponseCode.SUCCESSFUL : ResponseCode.SYSTEM_FAILURE);
        response.ResponseString = result.Message;
        response.TxIdentifier = request.TxIdentifier;
        response.CorrespondentRefNumber = response.CorrespondentRefNumber;
        response.ProcessingDateEST = DateTime.Now.ToString("MMddyyyyHHmmss");
        response.Reserved1 = concatData;
        response.Reserved2 = String.Format("{0} - {1}", signResult.Code, signResult.Message);
        return response;
    }

    [WebMethod, TraceExtension]
    public CancelTxResponse UTNetCancelTx(CancelTxRequest request)
    {
        CancelTxResponse response = new CancelTxResponse();
        ValidateResult validateResult = CancelTxValidator.ValidateCancelTxRequest(request);
        if (!validateResult.Success)
        {
            response.ResponseCode = String.Format("{0:d8}", validateResult.Code);
            response.ResponseString = validateResult.Message;
            return response;
        }
        UpdateResult result = TransactionManager.InsertCancelTxRequest(request);
        response.ResponseCode = String.Format("{0:d8}", result.Success ? ResponseCode.SUCCESSFUL : ResponseCode.SYSTEM_FAILURE);
        response.ResponseString = result.Message;
        response.TxIdentifier = request.TxIdentifier;
        response.CorrespondentRefNumber = response.CorrespondentRefNumber;
        response.ProcessingDateEST = DateTime.Now.ToString("MMddyyyyHHmmss");
        return response;
    }

    [WebMethod, TraceExtension]
    public InfoModifyResponse UTNetInfoModify(InfoModifyRequest request)
    {
        InfoModifyResponse response = new InfoModifyResponse();
        ValidateResult validateResult = InfoModifyValidator.ValidateInfoModifyRequest(request);
        if (!validateResult.Success)
        {
            response.ResponseCode = String.Format("{0:d8}", validateResult.Code);
            response.ResponseString = validateResult.Message;
            return response;
        }
        UpdateResult result = TransactionManager.InsertInfoModifyRequest(request);
        response.ResponseCode = String.Format("{0:d8}", result.Success ? ResponseCode.SUCCESSFUL : ResponseCode.SYSTEM_FAILURE);
        response.ResponseString = result.Message;
        response.TxIdentifier = request.TxIdentifier;
        response.CorrespondentRefNumber = response.CorrespondentRefNumber;
        response.ProcessingDateEST = DateTime.Now.ToString("MMddyyyyHHmmss");
        return response;
    }

    [WebMethod, TraceExtension]
    public NotificationResponse UTNetGetNotification(NotificationRequest request)
    {
        NotificationResponse response = new NotificationResponse();
        ValidateResult validateResult = NotificationValidator.ValidateNotificationRequest(request);
        if (!validateResult.Success)
        {
            response.ResponseCode = String.Format("{0:d8}", validateResult.Code);
            response.ResponseString = validateResult.Message;
            return response;
        }
        UpdateResult result = new UpdateResult(UpdateResult.SUCCESSFUL, "Successful");// TransactionManager.InsertNotificationRequest(request);
        response.ResponseCode = String.Format("{0:d8}", result.Success ? ResponseCode.SUCCESSFUL : ResponseCode.SYSTEM_FAILURE);
        response.ResponseString = result.Message;
        response.NotificationData = TransactionManager.GetNotificationList(request);
        return response;
    }

    [WebMethod, TraceExtension]
    public NotificationConfirmResponse UTNetNotificationConfirm(NotificationConfirmRequest request)
    {
        NotificationConfirmResponse response = new NotificationConfirmResponse();
        ValidateResult validateResult = NotificationConfirmValidator.ValidateNotificationConfirmRequest(request);
        if (!validateResult.Success)
        {
            response.ResponseCode = String.Format("{0:d8}", validateResult.Code);
            response.ResponseString = validateResult.Message;
            return response;
        }
        UpdateResult result = TransactionManager.InsertNotificationConfirmRequest(request);
        response.ResponseCode = String.Format("{0:d8}", result.Success ? ResponseCode.SUCCESSFUL : ResponseCode.SYSTEM_FAILURE);
        response.ResponseString = result.Message;
        return response;
    }

    [WebMethod, TraceExtension]
    public ValidateAccountResponse UTValidateAccount(ValidateAccountRequest request)
    {
        ValidateAccountResponse response = new ValidateAccountResponse();
        if (!GeneralValidator.AuthenticateRequest(request))
        {
            response.ResponseCode = "19907002";
            response.ResponseString = "Malicious Access";
            return response;
        }
        TransactionManager.InsertValidateAccountRequest(request);
        ValidateResult result = AccountValidator.ValidateAccount(request);
        response.ResponseCode = "00000000";
        response.ValidationResult = result.Code.ToString();
        response.ResponseString = result.Message;
        return response;
    }

    [WebMethod, TraceExtension]
    public RespGetName GetInfoQuickTran(int key, string account, string benbank)
    {
        RespGetName resp = new RespGetName();
        //if (!CheckKey(key))
        //{
        //    resp.code = "98";
        //    return resp;
        //}
        resp = HttpUtil.GetName(account, benbank);
        return resp;
    }
}
