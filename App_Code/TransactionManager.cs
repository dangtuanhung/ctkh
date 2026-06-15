using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
using System.Web;
using System.Web.Configuration;

public static class TransactionManager
{
    private static readonly string CONNSTRING = WebConfigurationManager.ConnectionStrings["MoneyTransferCS"].ConnectionString;
    private static readonly string RECEIPT_ROOT = WebConfigurationManager.AppSettings["ReceiptRoot"];
    private const string INSERT_CREATETX_REQUEST =
       @"INSERT INTO [CreateTxRequest] ([MachineId], [CorrespondentCode], [TxIdentifier], [CorrespondentRefNumber], [OriginalCompanyCode], [OriginalAmount], [OriginalCurrency], [PaymentAmount], [PaymentCurrency], [PaymentCountry], [PaymentType], [PaymentLocation], [AccountNumber], [AccountType], [PayingAgentBranchCode], [Content], [BeneFirstName], [BeneMidName], [BeneLastName], [BeneSecondLastName], [BeneAddress1], [BeneAddress2], [BeneCity], [BeneState], [BeneCountry], [BenePostalCode], [BenePhone], [BeneIdentificationNumber], [BeneBankCode], [BeneBankName], [Bene2FirstName], [Bene2MidName], [Bene2LastName], [Bene2SecondLastName], [Bene2Phone], [SenderFirstName], [SenderMidName], [SenderLastName], [SenderSecondLastName], [Reserved1], [Reserved2], [Reserved3], [DeliveryPartnerCode], [TxSource], [RequestTime], [SenderDOB], [BenDOB])
         VALUES (@MachineId, @CorrespondentCode, @TxIdentifier, @CorrespondentRefNumber, @OriginalCompanyCode, @OriginalAmount, @OriginalCurrency, @PaymentAmount, @PaymentCurrency, @PaymentCountry, @PaymentType, @PaymentLocation, @AccountNumber, @AccountType, @PayingAgentBranchCode, @Content, @BeneFirstName, @BeneMidName, @BeneLastName, @BeneSecondLastName, @BeneAddress1, @BeneAddress2, @BeneCity, @BeneState, @BeneCountry, @BenePostalCode, @BenePhone, @BeneIdentificationNumber, @BeneBankCode, @BeneBankName, @Bene2FirstName, @Bene2MidName, @Bene2LastName, @Bene2SecondLastName, @Bene2Phone, @SenderFirstName, @SenderMidName, @SenderLastName, @SenderSecondLastName, @Reserved1, @Reserved2, @Reserved3, @DeliveryPartnerCode, @TxSource, GETDATE(), @BeneDateOfBirth, @SenderDateOfBirth)";
    private const string INSERT_TXDATA =
       @"INSERT INTO [TxData] ([MachineId], [CorrespondentCode], [TxIdentifier], [CorrespondentRefNumber], [OriginalCompanyCode], [OriginalAmount], [OriginalCurrency], [PaymentAmount], [PaymentCurrency], [PaymentCountry], [PaymentType], [PaymentLocation], [AccountNumber], [AccountType], [PayingAgentBranchCode], [Content], [BeneFirstName], [BeneMidName], [BeneLastName], [BeneSecondLastName], [BeneAddress1], [BeneAddress2], [BeneCity], [BeneState], [BeneCountry], [BenePostalCode], [BenePhone], [BeneIdentificationNumber], [BeneBankCode], [BeneBankName], [Bene2FirstName], [Bene2MidName], [Bene2LastName], [Bene2SecondLastName], [Bene2Phone], [SenderFirstName], [SenderMidName], [SenderLastName], [SenderSecondLastName], [Reserved1], [Reserved2], [Reserved3], [DeliveryPartnerCode], [TxSource], [CompanyID], [Status], [CreateTime], [ScanStatus], [SenderDOB], [BenDOB])
         VALUES (@MachineId, @CorrespondentCode, @TxIdentifier, @CorrespondentRefNumber, @OriginalCompanyCode, @OriginalAmount, @OriginalCurrency, @PaymentAmount, @PaymentCurrency, @PaymentCountry, @PaymentType, @PaymentLocation, @AccountNumber, @AccountType, @PayingAgentBranchCode, @Content, @BeneFirstName, @BeneMidName, @BeneLastName, @BeneSecondLastName, @BeneAddress1, @BeneAddress2, @BeneCity, @BeneState, @BeneCountry, @BenePostalCode, @BenePhone, @BeneIdentificationNumber, @BeneBankCode, @BeneBankName, @Bene2FirstName, @Bene2MidName, @Bene2LastName, @Bene2SecondLastName, @Bene2Phone, @SenderFirstName, @SenderMidName, @SenderLastName, @SenderSecondLastName, @Reserved1, @Reserved2, @Reserved3, @DeliveryPartnerCode, @TxSource, @CompanyID, @Status, GETDATE(), 0, @BeneDateOfBirth, @SenderDateOfBirth)";
    private const string INSERT_CANCELTX_REQUEST =
       @"INSERT INTO [CancelTxRequest] ([MachineId], [CorrespondentCode], [TxIdentifier], [CorrespondentRefNumber], [ProcessingDateLocal], [CancellationFee], [Reserved1], [Reserved2], [Reserved3], [TxSource], [RequestTime])
         VALUES (@MachineId, @CorrespondentCode, @TxIdentifier, @CorrespondentRefNumber, @ProcessingDateLocal, @CancellationFee, @Reserved1, @Reserved2, @Reserved3, @TxSource, GETDATE())";
    private const string UPDATE_TXDATA_CANCEL =
       @"UPDATE [TxData]
            SET [MachineId] = @MachineId, [CorrespondentCode] = @CorrespondentCode, [CorrespondentRefNumber] = @CorrespondentRefNumber,
                [Status] = @Status, [ScanStatus] = 0, [UpdateTime] = GETDATE()
          WHERE [TxIdentifier] = @TxIdentifier
            AND [Status] IN ('N', 'W', 'M')
            AND [TxSource] = @TxSource";
    private const string INSERT_INFOMODIFY_REQUEST =
       @"INSERT INTO [InfoModifyRequest] ([MachineId], [CorrespondentCode], [TxIdentifier], [CorrespondentRefNumber], [BeneFirstName], [BeneMidName], [BeneLastName], [BeneSecondLastName], [BeneAddress1], [BeneAddress2], [BeneCity], [BeneState], [BenePostalCode], [BenePhone], [BeneIdentificationNumber], [AccountNumber], [AccountType], [PayingAgentBranchCode], [Reserved1], [Reserved2], [Reserved3], [TxSource], [RequestTime])
         VALUES (@MachineId, @CorrespondentCode, @TxIdentifier, @CorrespondentRefNumber, @BeneFirstName, @BeneMidName, @BeneLastName, @BeneSecondLastName, @BeneAddress1, @BeneAddress2, @BeneCity, @BeneState, @BenePostalCode, @BenePhone, @BeneIdentificationNumber, @AccountNumber, @AccountType, @PayingAgentBranchCode, @Reserved1, @Reserved2, @Reserved3, @TxSource, GETDATE())";
    private const string UPDATE_TXDATA_MODIFY =
       @"UPDATE [TxData]
            SET [MachineId] = @MachineId, [CorrespondentCode] = @CorrespondentCode, [CorrespondentRefNumber] = @CorrespondentRefNumber,
                [Status] = @Status, [ScanStatus] = 0, [UpdateTime] = GETDATE()
                {0}
          WHERE [TxIdentifier] = @TxIdentifier
            AND [Status] IN ('N', 'W', 'M')
            AND [TxSource] = @TxSource";
    private const string INSERT_NOTIFICATION_REQUEST =
       @"INSERT INTO [NotificationRequest] ([MachineId], [CorrespondentCode], [NotificationCount], [Reserved1], [Reserved2], [Reserved3], [TxSource], [RequestTime])
         VALUES (@MachineId, @CorrespondentCode, @NotificationCount, @Reserved1, @Reserved2, @Reserved3, @TxSource, GETDATE())";
    private const string SELECT_NOTIFICATION_DATA =
       @"SELECT TOP {0} * FROM [TxNotificationData]
          WHERE [Status] = 'N'
            AND [TxSource] = @TxSource";
    private const string INSERT_NOTIFICATIONCONFIRM_REQUEST =
       @"INSERT INTO [NotificationConfirmRequest] ([MachineId], [CorrespondentCode], [TxIdentifier], [CorrespondentRefNumber], [NotificationRefNumber], [Reserved1], [Reserved2], [Reserved3], [TxSource], [RequestTime])
         VALUES (@MachineId, @CorrespondentCode, @TxIdentifier, @CorrespondentRefNumber, @NotificationRefNumber, @Reserved1, @Reserved2, @Reserved3, @TxSource, GETDATE())";
    private const string UPDATE_NOTIFICATION_DATA_STATUS =
       @"UPDATE [TxNotificationData]
            SET [Status] = 'C'
          WHERE [NotificationRefNumber] = @NotificationRefNumber
            AND [TxSource] = @TxSource";
    private const string INSERT_VALIDATEACCOUNT_REQUEST =
       @"INSERT INTO [ValidateAccountRequest] ([MachineId], [CorrespondentCode], [CorrespondentRefNumber], [AccountNumber], [AccountType], [PaymentCurrency], [BeneFirstName], [BeneMidName], [BeneLastName], [BeneSecondLastName], [Reserved1], [Reserved2], [Reserved3], [TxSource], [RequestTime])
         VALUES (@MachineId, @CorrespondentCode, @CorrespondentRefNumber, @AccountNumber, @AccountType, @PaymentCurrency, @BeneFirstName, @BeneMidName, @BeneLastName, @BeneSecondLastName, @Reserved1, @Reserved2, @Reserved3, @TxSource, GETDATE())";

    public static UpdateResult InsertCreateTxRequest(CreateTxRequest request, bool validExrate)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            conn.Open();
            txn = conn.BeginTransaction();
            cmd = CreateInsertCreateTxRequestCommand(conn, txn, request);
            int rows = cmd.ExecuteNonQuery();
            bool ok = rows > 0;
            cmd = CreateInsertTxDataCommand(conn, txn, request, validExrate);
            rows = cmd.ExecuteNonQuery();
            ok &= rows > 0;
            txn.Commit();
            if (ok)
                return new UpdateResult(0, "Successful");
            else
                return new UpdateResult(1, "Update error: no row affected");
        }
        catch (Exception e)
        {
            txn.Rollback();
            Logger.LogException(e, "InsertCreateTxRequest");
            return new UpdateResult(90, e.Message);
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    private static SqlCommand CreateInsertCreateTxRequestCommand(SqlConnection conn, SqlTransaction txn, CreateTxRequest request)
    {
        SqlCommand cmd = new SqlCommand(INSERT_CREATETX_REQUEST, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@OriginalCompanyCode", SqlDbType.VarChar, 10, request.OriginalCompanyCode);
        DBUtil.SafeAddParameter(cmd, "@OriginalAmount", SqlDbType.Money, SafeConvert.ToDecimal(request.OriginalAmount));
        DBUtil.SafeAddParameter(cmd, "@OriginalCurrency", SqlDbType.VarChar, 3, request.OriginalCurrency);
        DBUtil.SafeAddParameter(cmd, "@PaymentAmount", SqlDbType.Money, SafeConvert.ToDecimal(request.PaymentAmount));
        DBUtil.SafeAddParameter(cmd, "@PaymentCurrency", SqlDbType.VarChar, 3, request.PaymentCurrency);
        DBUtil.SafeAddParameter(cmd, "@PaymentCountry", SqlDbType.VarChar, 2, request.PaymentCountry);
        DBUtil.SafeAddParameter(cmd, "@PaymentType", SqlDbType.VarChar, 3, request.PaymentType);
        DBUtil.SafeAddParameter(cmd, "@PaymentLocation", SqlDbType.VarChar, 16, request.PaymentLocation);
        DBUtil.SafeAddParameter(cmd, "@AccountNumber", SqlDbType.VarChar, 30, request.AccountNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountType", SqlDbType.VarChar, 30, request.AccountType);
        DBUtil.SafeAddParameter(cmd, "@PayingAgentBranchCode", SqlDbType.VarChar, 16, request.PayingAgentBranchCode);
        DBUtil.SafeAddParameter(cmd, "@Content", SqlDbType.NVarChar, 256, request.Content);
        DBUtil.SafeAddParameter(cmd, "@BeneFirstName", SqlDbType.NVarChar, 30, request.BeneFirstName);
        DBUtil.SafeAddParameter(cmd, "@BeneMidName", SqlDbType.NVarChar, 30, request.BeneMidName);
        DBUtil.SafeAddParameter(cmd, "@BeneLastName", SqlDbType.NVarChar, 30, request.BeneLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneSecondLastName", SqlDbType.NVarChar, 30, request.BeneSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress1", SqlDbType.NVarChar, 60, request.BeneAddress1);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress2", SqlDbType.NVarChar, 60, request.BeneAddress2);
        DBUtil.SafeAddParameter(cmd, "@BeneCity", SqlDbType.NVarChar, 60, request.BeneCity);
        DBUtil.SafeAddParameter(cmd, "@BeneState", SqlDbType.NVarChar, 60, request.BeneState);
        DBUtil.SafeAddParameter(cmd, "@BeneCountry", SqlDbType.VarChar, 2, request.BeneCountry);
        DBUtil.SafeAddParameter(cmd, "@BenePostalCode", SqlDbType.VarChar, 20, request.BenePostalCode);
        DBUtil.SafeAddParameter(cmd, "@BenePhone", SqlDbType.VarChar, 30, request.BenePhone);
        DBUtil.SafeAddParameter(cmd, "@BeneIdentificationNumber", SqlDbType.VarChar, 30, request.BeneIdentificationNumber);
        DBUtil.SafeAddParameter(cmd, "@BeneBankCode", SqlDbType.VarChar, 20, request.BeneBankCode);
        DBUtil.SafeAddParameter(cmd, "@BeneBankName", SqlDbType.VarChar, 100, request.BeneBankName);
        DBUtil.SafeAddParameter(cmd, "@Bene2FirstName", SqlDbType.NVarChar, 30, request.Bene2FirstName);
        DBUtil.SafeAddParameter(cmd, "@Bene2MidName", SqlDbType.NVarChar, 30, request.Bene2MidName);
        DBUtil.SafeAddParameter(cmd, "@Bene2LastName", SqlDbType.NVarChar, 30, request.Bene2LastName);
        DBUtil.SafeAddParameter(cmd, "@Bene2SecondLastName", SqlDbType.NVarChar, 30, request.Bene2SecondLastName);
        DBUtil.SafeAddParameter(cmd, "@Bene2Phone", SqlDbType.VarChar, 30, request.Bene2Phone);
        DBUtil.SafeAddParameter(cmd, "@SenderFirstName", SqlDbType.NVarChar, 30, request.SenderFirstName);
        DBUtil.SafeAddParameter(cmd, "@SenderMidName", SqlDbType.NVarChar, 30, request.SenderMidName);
        DBUtil.SafeAddParameter(cmd, "@SenderLastName", SqlDbType.NVarChar, 30, request.SenderLastName);
        DBUtil.SafeAddParameter(cmd, "@SenderSecondLastName", SqlDbType.NVarChar, 30, request.SenderSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@DeliveryPartnerCode", SqlDbType.VarChar, 20, request.DeliveryPartnerCode);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        DBUtil.SafeAddParameter(cmd, "@BeneDateOfBirth", SqlDbType.VarChar, 50, request.BeneDateOfBirth);
        DBUtil.SafeAddParameter(cmd, "@SenderDateOfBirth", SqlDbType.VarChar, 50, request.SenderDateOfBirth);
        return cmd;
    }

    private static SqlCommand CreateInsertTxDataCommand(SqlConnection conn, SqlTransaction txn, CreateTxRequest request, bool validExrate)
    {
        SqlCommand cmd = new SqlCommand(INSERT_TXDATA, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@OriginalCompanyCode", SqlDbType.VarChar, 10, request.OriginalCompanyCode);
        DBUtil.SafeAddParameter(cmd, "@OriginalAmount", SqlDbType.Money, SafeConvert.ToDecimal(request.OriginalAmount));
        DBUtil.SafeAddParameter(cmd, "@OriginalCurrency", SqlDbType.VarChar, 3, request.OriginalCurrency);
        DBUtil.SafeAddParameter(cmd, "@PaymentAmount", SqlDbType.Money, SafeConvert.ToDecimal(request.PaymentAmount));
        DBUtil.SafeAddParameter(cmd, "@PaymentCurrency", SqlDbType.VarChar, 3, request.PaymentCurrency);
        DBUtil.SafeAddParameter(cmd, "@PaymentCountry", SqlDbType.VarChar, 2, request.PaymentCountry);
        DBUtil.SafeAddParameter(cmd, "@PaymentType", SqlDbType.VarChar, 3, request.PaymentType);
        DBUtil.SafeAddParameter(cmd, "@PaymentLocation", SqlDbType.VarChar, 16, request.PaymentLocation);
        DBUtil.SafeAddParameter(cmd, "@AccountNumber", SqlDbType.VarChar, 30, request.AccountNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountType", SqlDbType.VarChar, 30, request.AccountType);
        DBUtil.SafeAddParameter(cmd, "@PayingAgentBranchCode", SqlDbType.VarChar, 16, request.PayingAgentBranchCode);
        DBUtil.SafeAddParameter(cmd, "@Content", SqlDbType.NVarChar, 256, request.Content);
        DBUtil.SafeAddParameter(cmd, "@BeneFirstName", SqlDbType.NVarChar, 30, request.BeneFirstName);
        DBUtil.SafeAddParameter(cmd, "@BeneMidName", SqlDbType.NVarChar, 30, request.BeneMidName);
        DBUtil.SafeAddParameter(cmd, "@BeneLastName", SqlDbType.NVarChar, 30, request.BeneLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneSecondLastName", SqlDbType.NVarChar, 30, request.BeneSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress1", SqlDbType.NVarChar, 60, request.BeneAddress1);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress2", SqlDbType.NVarChar, 60, request.BeneAddress2);
        DBUtil.SafeAddParameter(cmd, "@BeneCity", SqlDbType.NVarChar, 60, request.BeneCity);
        DBUtil.SafeAddParameter(cmd, "@BeneState", SqlDbType.NVarChar, 60, request.BeneState);
        DBUtil.SafeAddParameter(cmd, "@BeneCountry", SqlDbType.VarChar, 2, request.BeneCountry);
        DBUtil.SafeAddParameter(cmd, "@BenePostalCode", SqlDbType.VarChar, 20, request.BenePostalCode);
        DBUtil.SafeAddParameter(cmd, "@BenePhone", SqlDbType.VarChar, 30, request.BenePhone);
        DBUtil.SafeAddParameter(cmd, "@BeneIdentificationNumber", SqlDbType.VarChar, 30, request.BeneIdentificationNumber);
        DBUtil.SafeAddParameter(cmd, "@BeneBankCode", SqlDbType.VarChar, 20, request.BeneBankCode);
        DBUtil.SafeAddParameter(cmd, "@BeneBankName", SqlDbType.VarChar, 100, request.BeneBankName);
        DBUtil.SafeAddParameter(cmd, "@Bene2FirstName", SqlDbType.NVarChar, 30, request.Bene2FirstName);
        DBUtil.SafeAddParameter(cmd, "@Bene2MidName", SqlDbType.NVarChar, 30, request.Bene2MidName);
        DBUtil.SafeAddParameter(cmd, "@Bene2LastName", SqlDbType.NVarChar, 30, request.Bene2LastName);
        DBUtil.SafeAddParameter(cmd, "@Bene2SecondLastName", SqlDbType.NVarChar, 30, request.Bene2SecondLastName);
        DBUtil.SafeAddParameter(cmd, "@Bene2Phone", SqlDbType.VarChar, 30, request.Bene2Phone);
        DBUtil.SafeAddParameter(cmd, "@SenderFirstName", SqlDbType.NVarChar, 30, request.SenderFirstName);
        DBUtil.SafeAddParameter(cmd, "@SenderMidName", SqlDbType.NVarChar, 30, request.SenderMidName);
        DBUtil.SafeAddParameter(cmd, "@SenderLastName", SqlDbType.NVarChar, 30, request.SenderLastName);
        DBUtil.SafeAddParameter(cmd, "@SenderSecondLastName", SqlDbType.NVarChar, 30, request.SenderSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@DeliveryPartnerCode", SqlDbType.VarChar, 20, request.DeliveryPartnerCode);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        DBUtil.SafeAddParameter(cmd, "@CompanyID", SqlDbType.Int, request.GetDeliveryPartnerID());
        DBUtil.SafeAddParameter(cmd, "@Status", SqlDbType.Char, 1, validExrate ? TxStatus.NEW : TxStatus.OVERRATE);
        DBUtil.SafeAddParameter(cmd, "@BeneDateOfBirth", SqlDbType.VarChar, 50, request.BeneDateOfBirth);
        DBUtil.SafeAddParameter(cmd, "@SenderDateOfBirth", SqlDbType.VarChar, 50, request.SenderDateOfBirth);
        return cmd;
    }

    public static UpdateResult InsertCancelTxRequest(CancelTxRequest request)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            conn.Open();
            txn = conn.BeginTransaction();
            cmd = CreateInsertCancelTxRequestCommand(conn, txn, request);
            int rows = cmd.ExecuteNonQuery();
            bool ok = rows > 0;
            cmd = CreateUpdateTxDataCancelCommand(conn, txn, request);
            rows = cmd.ExecuteNonQuery();
            ok &= rows > 0;
            txn.Commit();
            if (ok)
                return new UpdateResult(0, "Successful");
            else
                return new UpdateResult(1, "Update error: no row affected");
        }
        catch (Exception e)
        {
            txn.Rollback();
            Logger.LogException(e, "InsertCancelTxRequest");
            return new UpdateResult(90, e.Message);
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    private static SqlCommand CreateInsertCancelTxRequestCommand(SqlConnection conn, SqlTransaction txn, CancelTxRequest request)
    {
        SqlCommand cmd = new SqlCommand(INSERT_CANCELTX_REQUEST, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@ProcessingDateLocal", SqlDbType.DateTime, SafeConvert.ParseMMDDYYYYHH24MISS(request.ProcessingDateLocal));
        DBUtil.SafeAddParameter(cmd, "@CancellationFee", SqlDbType.Money, SafeConvert.ToDecimal(request.CancellationFee));
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return cmd;
    }

    private static SqlCommand CreateUpdateTxDataCancelCommand(SqlConnection conn, SqlTransaction txn, CancelTxRequest request)
    {
        SqlCommand cmd = new SqlCommand(UPDATE_TXDATA_CANCEL, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@Status", SqlDbType.Char, 1, TxStatus.CANCELLED);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return cmd;
    }

    public static UpdateResult InsertInfoModifyRequest(InfoModifyRequest request)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            conn.Open();
            txn = conn.BeginTransaction();
            cmd = CreateInsertInfoModifyRequestCommand(conn, txn, request);
            int rows = cmd.ExecuteNonQuery();
            bool ok = rows > 0;
            cmd = CreateUpdateTxDataModifyCommand(conn, txn, request);
            rows = cmd.ExecuteNonQuery();
            ok &= rows > 0;
            txn.Commit();
            if (ok)
                return new UpdateResult(0, "Successful");
            else
                return new UpdateResult(1, "Update error: no row affected");
        }
        catch (Exception e)
        {
            txn.Rollback();
            Logger.LogException(e, "InsertCancelTxRequest");
            return new UpdateResult(90, e.Message);
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    public static SqlCommand CreateInsertInfoModifyRequestCommand(SqlConnection conn, SqlTransaction txn, InfoModifyRequest request)
    {
        SqlCommand cmd = new SqlCommand(INSERT_INFOMODIFY_REQUEST, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@BeneFirstName", SqlDbType.NVarChar, 30, request.BeneFirstName);
        DBUtil.SafeAddParameter(cmd, "@BeneMidName", SqlDbType.NVarChar, 30, request.BeneMidName);
        DBUtil.SafeAddParameter(cmd, "@BeneLastName", SqlDbType.NVarChar, 30, request.BeneLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneSecondLastName", SqlDbType.NVarChar, 30, request.BeneSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress1", SqlDbType.NVarChar, 60, request.BeneAddress1);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress2", SqlDbType.NVarChar, 60, request.BeneAddress2);
        DBUtil.SafeAddParameter(cmd, "@BeneCity", SqlDbType.NVarChar, 60, request.BeneCity);
        DBUtil.SafeAddParameter(cmd, "@BeneState", SqlDbType.NVarChar, 60, request.BeneState);
        DBUtil.SafeAddParameter(cmd, "@BenePostalCode", SqlDbType.VarChar, 20, request.BenePostalCode);
        DBUtil.SafeAddParameter(cmd, "@BenePhone", SqlDbType.VarChar, 30, request.BenePhone);
        DBUtil.SafeAddParameter(cmd, "@BeneIdentificationNumber", SqlDbType.VarChar, 30, request.BeneIdentificationNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountNumber", SqlDbType.VarChar, 30, request.AccountNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountType", SqlDbType.VarChar, 30, request.AccountType);
        DBUtil.SafeAddParameter(cmd, "@PayingAgentBranchCode", SqlDbType.VarChar, 16, request.PayingAgentBranchCode);
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return cmd;
    }

    private static SqlCommand CreateUpdateTxDataModifyCommand(SqlConnection conn, SqlTransaction txn, InfoModifyRequest request)
    {
        string modify = String.Empty;
        if (!String.IsNullOrEmpty(request.BeneFirstName))
            modify += ", [BeneFirstName] = @BeneFirstName";
        if (!String.IsNullOrEmpty(request.BeneMidName))
            modify += ", [BeneMidName] = @BeneMidName";
        if (!String.IsNullOrEmpty(request.@BeneLastName))
            modify += ", [BeneLastName] = @BeneLastName";
        if (!String.IsNullOrEmpty(request.BeneSecondLastName))
            modify += ", [BeneSecondLastName] = @BeneSecondLastName";
        if (!String.IsNullOrEmpty(request.BeneAddress1))
            modify += ", [BeneAddress1] = @BeneAddress1";
        if (!String.IsNullOrEmpty(request.BeneAddress2))
            modify += ", [BeneAddress2] = @BeneAddress2";
        if (!String.IsNullOrEmpty(request.@BeneCity))
            modify += ", [BeneCity] = @BeneCity";
        if (!String.IsNullOrEmpty(request.BeneState))
            modify += ", [BeneState] = @BeneState";
        if (!String.IsNullOrEmpty(request.BenePostalCode))
            modify += ", [BenePostalCode] = @BenePostalCode";
        if (!String.IsNullOrEmpty(request.BenePhone))
            modify += ", [BenePhone] = @BenePhone";
        if (!String.IsNullOrEmpty(request.BeneIdentificationNumber))
            modify += ", [BeneIdentificationNumber] = @BeneIdentificationNumber";
        if (!String.IsNullOrEmpty(request.AccountNumber))
            modify += ", [AccountNumber] = @AccountNumber";
        if (!String.IsNullOrEmpty(request.@AccountType))
            modify += ", [AccountType] = @AccountType";
        if (!String.IsNullOrEmpty(request.PayingAgentBranchCode))
            modify += ", [PayingAgentBranchCode] = @PayingAgentBranchCode";
        if (!String.IsNullOrEmpty(request.Reserved1))
            modify += ", [Reserved1] = @Reserved1";
        string query = String.Format(UPDATE_TXDATA_MODIFY, modify);
        SqlCommand cmd = new SqlCommand(query, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@BeneFirstName", SqlDbType.NVarChar, 30, request.BeneFirstName);
        DBUtil.SafeAddParameter(cmd, "@BeneMidName", SqlDbType.NVarChar, 30, request.BeneMidName);
        DBUtil.SafeAddParameter(cmd, "@BeneLastName", SqlDbType.NVarChar, 30, request.BeneLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneSecondLastName", SqlDbType.NVarChar, 30, request.BeneSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress1", SqlDbType.NVarChar, 60, request.BeneAddress1);
        DBUtil.SafeAddParameter(cmd, "@BeneAddress2", SqlDbType.NVarChar, 60, request.BeneAddress2);
        DBUtil.SafeAddParameter(cmd, "@BeneCity", SqlDbType.NVarChar, 60, request.BeneCity);
        DBUtil.SafeAddParameter(cmd, "@BeneState", SqlDbType.NVarChar, 60, request.BeneState);
        DBUtil.SafeAddParameter(cmd, "@BenePostalCode", SqlDbType.VarChar, 20, request.BenePostalCode);
        DBUtil.SafeAddParameter(cmd, "@BenePhone", SqlDbType.VarChar, 30, request.BenePhone);
        DBUtil.SafeAddParameter(cmd, "@BeneIdentificationNumber", SqlDbType.VarChar, 30, request.BeneIdentificationNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountNumber", SqlDbType.VarChar, 30, request.AccountNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountType", SqlDbType.VarChar, 30, request.AccountType);
        DBUtil.SafeAddParameter(cmd, "@PayingAgentBranchCode", SqlDbType.VarChar, 16, request.PayingAgentBranchCode);
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Status", SqlDbType.Char, 1, TxStatus.MODIFIED);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return cmd;
    }

    public static UpdateResult InsertNotificationRequest(NotificationRequest request)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        SqlCommand cmd = new SqlCommand(INSERT_NOTIFICATION_REQUEST, conn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@NotificationCount", SqlDbType.Int, SafeConvert.ToInt32(request.NotificationCount));
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return DBUtil.ExecuteCommandResult(cmd);
    }

    public static NotificationItem[] GetNotificationList(NotificationRequest request)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        int max = SafeConvert.ToInt32(request.NotificationCount);
        if (max <= 0) return new NotificationItem[0];
        string query = String.Format(SELECT_NOTIFICATION_DATA, max);
        SqlCommand cmd = new SqlCommand(query, conn);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        SqlDataReader reader = null;
        try
        {
            conn.Open();
            reader = cmd.ExecuteReader();
            List<NotificationItem> list = new List<NotificationItem>(max);
            while (reader.Read())
            {
                NotificationItem item = new NotificationItem();
                item.NotificationRefNumber = SafeConvert.ToString(reader["NotificationRefNumber"]);
                item.Description = SafeConvert.ToString(reader["Description"]);
                item.TxIdentifier = SafeConvert.ToString(reader["TxIdentifier"]);
                item.CorrespondentRefNumber = SafeConvert.ToString(reader["CorrespondentRefNumber"]);
                item.NotificationType = SafeConvert.ToString(reader["NotificationType"]);
                item.PayingAgent = SafeConvert.ToString(reader["PayingAgent"]);
                item.PayingAgentBranchCode = SafeConvert.ToString(reader["PayingAgentBranchCode"]);
                item.PayingAgentDeptCode = SafeConvert.ToString(reader["PayingAgentDeptCode"]);
                item.PayingAgentOperator = SafeConvert.ToString(reader["PayingAgentOperator"]);
                item.PayingAgentOperatorName = SafeConvert.ToString(reader["PayingAgentOperatorName"]);
                item.BeneIdentificationNumber = SafeConvert.ToString(reader["BeneIdentificationNumber"]);
                item.BeneIdentificationType = SafeConvert.ToString(reader["BeneIdentificationType"]);
                item.BeneIdIssueDate = String.Format("{0:MMddyyyy}", SafeConvert.ToDateTime(reader["BeneIdIssueDate"]));
                item.BeneIdExpiryDate = String.Format("{0:MMddyyyy}", SafeConvert.ToDateTime(reader["BeneIdExpiryDate"]));
                item.BeneIdIssueCountry = SafeConvert.ToString(reader["BeneIdIssueCountry"]);
                item.PaymentLocalTime = String.Format("{0:MMddyyyyHHmmss}", SafeConvert.ToDateTime(reader["PaymentLocalTime"]));
                item.ReasonForReversal = SafeConvert.ToString(reader["ReasonForReversal"]);
                item.ReversalLocalTime = String.Format("{0:MMddyyyyHHmmss}", SafeConvert.ToDateTime(reader["ReversalLocalTime"]));
                item.MessageText = SafeConvert.ToString(reader["MessageText"]);
                item.Reserved1 = SafeConvert.ToString(reader["Reserved1"]);
                item.Reserved2 = SafeConvert.ToString(reader["Reserved2"]);
                item.Reserved3 = SafeConvert.ToString(reader["Reserved3"]);
                item.FileURL = SafeConvert.ToString(reader["FileURL"]);
                if (!String.IsNullOrEmpty(item.FileURL))
                    item.FileURL = RECEIPT_ROOT + item.FileURL;
                item.PaymentRefNo = SafeConvert.ToString(reader["PaymentRefNo"]);
                item.RejectCode = SafeConvert.ToString(reader["RejectCode"]);
                if (String.IsNullOrEmpty(item.RejectCode))
                    item.RejectCode = "999";
                list.Add(item);
            }
            return list.ToArray();
        }
        catch (Exception e)
        {
            Logger.LogException(e);
            return new NotificationItem[0];
        }
        finally
        {
            if (reader != null) reader.Close();
            if (conn != null) conn.Close();
        }
    }

    public static UpdateResult InsertNotificationConfirmRequest(NotificationConfirmRequest request)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            conn.Open();
            txn = conn.BeginTransaction();
            cmd = CreateInsertNotificationConfirmRequestCommand(conn, txn, request);
            int rows = cmd.ExecuteNonQuery();
            bool ok = rows > 0;
            cmd = CreateUpdateNotificationDataStatusCommand(conn, txn, request);
            rows = cmd.ExecuteNonQuery();
            ok &= rows > 0;
            txn.Commit();
            if (ok)
                return new UpdateResult(0, "Successful");
            else
                return new UpdateResult(1, "Update error: no row affected");
        }
        catch (Exception e)
        {
            txn.Rollback();
            Logger.LogException(e, "InsertNotificationConfirmRequest");
            return new UpdateResult(90, e.Message);
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    private static SqlCommand CreateInsertNotificationConfirmRequestCommand(SqlConnection conn, SqlTransaction txn, NotificationConfirmRequest request)
    {
        SqlCommand cmd = new SqlCommand(INSERT_NOTIFICATIONCONFIRM_REQUEST, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, 20, request.TxIdentifier);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@NotificationRefNumber", SqlDbType.VarChar, 20, request.NotificationRefNumber);
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return cmd;
    }

    private static SqlCommand CreateUpdateNotificationDataStatusCommand(SqlConnection conn, SqlTransaction txn, NotificationConfirmRequest request)
    {
        SqlCommand cmd = new SqlCommand(UPDATE_NOTIFICATION_DATA_STATUS, conn, txn);
        DBUtil.SafeAddParameter(cmd, "@NotificationRefNumber", SqlDbType.VarChar, 20, request.NotificationRefNumber);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return cmd;
    }

    public static UpdateResult InsertValidateAccountRequest(ValidateAccountRequest request)
    {
        SqlConnection conn = new SqlConnection(CONNSTRING);
        SqlCommand cmd = new SqlCommand(INSERT_VALIDATEACCOUNT_REQUEST, conn);
        DBUtil.SafeAddParameter(cmd, "@MachineId", SqlDbType.VarChar, 16, request.MachineId);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentCode", SqlDbType.VarChar, 16, request.CorrespondentCode);
        DBUtil.SafeAddParameter(cmd, "@CorrespondentRefNumber", SqlDbType.VarChar, 20, request.CorrespondentRefNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountNumber", SqlDbType.VarChar, 30, request.AccountNumber);
        DBUtil.SafeAddParameter(cmd, "@AccountType", SqlDbType.VarChar, 30, request.AccountType);
        DBUtil.SafeAddParameter(cmd, "@PaymentCurrency", SqlDbType.VarChar, 3, request.PaymentCurrency);
        DBUtil.SafeAddParameter(cmd, "@BeneFirstName", SqlDbType.NVarChar, 30, request.BeneFirstName);
        DBUtil.SafeAddParameter(cmd, "@BeneMidName", SqlDbType.NVarChar, 30, request.BeneMidName);
        DBUtil.SafeAddParameter(cmd, "@BeneLastName", SqlDbType.NVarChar, 30, request.BeneLastName);
        DBUtil.SafeAddParameter(cmd, "@BeneSecondLastName", SqlDbType.NVarChar, 30, request.BeneSecondLastName);
        DBUtil.SafeAddParameter(cmd, "@Reserved1", SqlDbType.VarChar, 256, request.Reserved1);
        DBUtil.SafeAddParameter(cmd, "@Reserved2", SqlDbType.VarChar, 256, request.Reserved2);
        DBUtil.SafeAddParameter(cmd, "@Reserved3", SqlDbType.VarChar, 256, request.Reserved3);
        DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, request.GetTxSource());
        return DBUtil.ExecuteCommandResult(cmd);
    }
}
