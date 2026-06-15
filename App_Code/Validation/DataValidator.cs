using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
using System.Web;
using System.Web.Configuration;

namespace Validation
{
    public static class DataValidator
    {
        private static readonly string CONNSTRING = WebConfigurationManager.ConnectionStrings["MoneyTransferCS"].ConnectionString;
        private const string CHECK_CREATETX_REQUEST =
           @"SELECT [TxIdentifier] FROM [CreateTxRequest]
              WHERE [TxIdentifier] = @TxIdentifier
              UNION ALL
             SELECT [TxIdentifier] FROM [TxData]
              WHERE [TxIdentifier] = @TxIdentifier";
        private const string SELECT_TXDATA =
           @"SELECT * FROM [TxData]
              WHERE [TxIdentifier] = @TxIdentifier
                AND [TxSource] = @TxSource";
        private const string SELECT_TXNOTIFICATIONDATA =
           @"SELECT * FROM [TxNotificationData]
              WHERE [NotificationRefNumber] = @NotificationRefNumber
                AND [TxSource] = @TxSource";

        private static bool ExistTx(string txIdentifier)
        {
            SqlConnection conn = new SqlConnection(CONNSTRING);
            SqlCommand cmd = new SqlCommand(CHECK_CREATETX_REQUEST, conn);
            DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, txIdentifier);
            SqlDataReader reader = null;
            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                return reader.HasRows;
            }
            catch (Exception e)
            {
                Logger.LogException(e, "ExistTx");
                throw new TemporaryException(e.Message);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null) conn.Close();
            }
        }

        public static void CheckDuplicateTx(CreateTxRequest request)
        {
            if (ExistTx(request.TxIdentifier))
                throw new TransactionExistException(request.TxIdentifier);
        }

        private static char? SelectTxDataStatus(int txSource, string txIdentifier)
        {
            SqlConnection conn = new SqlConnection(CONNSTRING);
            SqlCommand cmd = new SqlCommand(SELECT_TXDATA, conn);
            DBUtil.SafeAddParameter(cmd, "@TxIdentifier", SqlDbType.VarChar, txIdentifier);
            DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, txSource);
            SqlDataReader reader = null;
            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                return SafeConvert.ToChar(reader["Status"]);
            }
            catch (Exception e)
            {
                Logger.LogException(e, "SelectTxDataStatus");
                throw new TemporaryException(e.Message);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null) conn.Close();
            }
        }

        public static void CheckCancelTx(CancelTxRequest request)
        {
            char? status = SelectTxDataStatus(request.GetTxSource(), request.TxIdentifier);
            if (status == null)
                throw new TransactionNotExistException(request.TxIdentifier);
            if (status == TxStatus.CANCELLED)
                throw new TransactionCancelledException(request.TxIdentifier);
            else if (status == TxStatus.ACCEPTED)
                throw new TransactionPaidException(request.TxIdentifier);
            else if (status != TxStatus.NEW && status != TxStatus.MODIFIED && status != TxStatus.WAITING)
                throw new TransactionLockedException(request.TxIdentifier);
        }

        public static void CheckModifyTx(InfoModifyRequest request)
        {
            char? status = SelectTxDataStatus(request.GetTxSource(), request.TxIdentifier);
            if (status == null)
                throw new TransactionNotExistException(request.TxIdentifier);
            if (status == TxStatus.CANCELLED)
                throw new TransactionCancelledException(request.TxIdentifier);
            else if (status == TxStatus.ACCEPTED)
                throw new TransactionPaidException(request.TxIdentifier);
            else if (status != TxStatus.NEW && status != TxStatus.MODIFIED && status != TxStatus.WAITING)
                throw new TransactionLockedException(request.TxIdentifier);
        }

        private static char? SelectTxNotificationDataStatus(int txSource, string notificationRefNumber)
        {
            SqlConnection conn = new SqlConnection(CONNSTRING);
            SqlCommand cmd = new SqlCommand(SELECT_TXNOTIFICATIONDATA, conn);
            DBUtil.SafeAddParameter(cmd, "@NotificationRefNumber", SqlDbType.VarChar, notificationRefNumber);
            DBUtil.SafeAddParameter(cmd, "@TxSource", SqlDbType.Int, txSource);
            SqlDataReader reader = null;
            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                return SafeConvert.ToChar(reader["Status"]);
            }
            catch (Exception e)
            {
                Logger.LogException(e, "SelectTxNotificationDataStatus");
                throw new TemporaryException(e.Message);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (conn != null) conn.Close();
            }
        }

        public static void CheckNotificationConfirm(NotificationConfirmRequest request)
        {
            char? status = SelectTxNotificationDataStatus(request.GetTxSource(), request.NotificationRefNumber);
            if (status == null)
                throw new NotificationNotFoundException(request.NotificationRefNumber);
            if (status == TxNotificationStatus.CONFIRMED)
                throw new NotificationConfirmedException(request.NotificationRefNumber);
        }
    }
}
