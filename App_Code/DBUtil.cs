using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

public static class DBUtil
{
    public static bool ExecuteCommand(DbCommand cmd)
    {
        DbConnection conn = cmd.Connection;
        try
        {
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
        catch (Exception e)
        {
            Logger.LogException(e);
            return false;
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    public static UpdateResult ExecuteCommandResult(DbCommand cmd)
    {
        DbConnection conn = cmd.Connection;
        try
        {
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
                return new UpdateResult(0, rows + " rows affected");
            else
                return new UpdateResult(1, rows + " rows affected");
        }
        catch (Exception e)
        {
            Logger.LogException(e);
            return new UpdateResult(90, e.GetType().Name + "." + e.Message);
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    public static int ExecuteScalar(DbCommand cmd)
    {
        DbConnection conn = cmd.Connection;
        try
        {
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
        catch (Exception e)
        {
            Logger.LogException(e);
            return 0;
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    public static DataSet GetDataSet(DbDataAdapter adapter)
    {
        DbConnection conn = adapter.SelectCommand.Connection;
        try
        {
            DataSet dataset = new DataSet();
            adapter.Fill(dataset);
            return dataset;
        }
        catch (Exception e)
        {
            Logger.LogException(e);
            return null;
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    public static DataTable GetDataTable(DbDataAdapter adapter)
    {
        DbConnection conn = adapter.SelectCommand.Connection;
        try
        {
            DataSet dataset = new DataSet();
            adapter.Fill(dataset);
            return dataset.Tables[0];
        }
        catch (Exception e)
        {
            Logger.LogException(e);
            return null;
        }
        finally
        {
            if (conn != null) conn.Close();
        }
    }

    public static void SafeAddParameter(SqlCommand cmd, string parameterName, SqlDbType sqlDbType, object value)
    {
        object addValue = value != null ? value : DBNull.Value;
        cmd.Parameters.Add(parameterName, sqlDbType).Value = addValue;
    }

    public static void SafeAddParameter(SqlCommand cmd, string parameterName, SqlDbType sqlDbType, int size, object value)
    {
        object addValue = value != null ? value : DBNull.Value;
        cmd.Parameters.Add(parameterName, sqlDbType, size).Value = addValue;
    }
}
