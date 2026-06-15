using System;

public static class SafeConvert
{
    public static int ToInt32(object o)
    {
        return ToInt32(o, 0);
    }
    public static string SafeTrim(string s)
    {
        if (s == null) return null;
        return s.Trim();
    }
    public static int ToInt32(object o, int def)
    {
        try
        {
            return Convert.ToInt32(o);
        }
        catch
        {
            return def;
        }
    }

    public static long ToInt64(object o)
    {
        return ToInt64(o, 0);
    }

    public static long ToInt64(object o, long def)
    {
        try
        {
            return Convert.ToInt64(o);
        }
        catch
        {
            return def;
        }
    }

    public static string ToString(object o)
    {
        return ToString(o, String.Empty);
    }

    public static string ToString(object o, string def)
    {
        try
        {
            return Convert.ToString(o);
        }
        catch
        {
            return def;
        }
    }

    public static bool ToBoolean(object o)
    {
        return ToBoolean(o, false);
    }

    public static bool ToBoolean(object o, bool def)
    {
        try
        {
            return Convert.ToBoolean(o);
        }
        catch
        {
            return def;
        }
    }

    public static char ToChar(object o)
    {
        return ToChar(o, (char)0);
    }

    public static char ToChar(object o, char def)
    {
        try
        {
            return Convert.ToChar(o);
        }
        catch
        {
            return def;
        }
    }

    public static double ToDouble(object o)
    {
        return ToDouble(o, 0);
    }

    public static double ToDouble(object o, double def)
    {
        try
        {
            return Convert.ToDouble(o);
        }
        catch
        {
            return def;
        }
    }

    public static decimal ToDecimal(object o)
    {
        return ToDecimal(o, 0);
    }

    public static decimal ToDecimal(object o, decimal def)
    {
        try
        {
            return Convert.ToDecimal(o);
        }
        catch
        {
            return def;
        }
    }

    public static DateTime ToDateTime(object o)
    {
        return ToDateTime(o, DateTime.MinValue);
    }

    public static DateTime ToDateTime(object o, DateTime def)
    {
        try
        {
            return Convert.ToDateTime(o);
        }
        catch
        {
            return def;
        }
    }

    public static DateTime ParseYYYYDDD(object o)
    {
        return ParseYYYYDDD(o, DateTime.MinValue);
    }

    public static DateTime ParseYYYYDDD(object o, DateTime def)
    {
        try
        {
            string s = SafeConvert.ToString(o);
            s = s.Trim().PadLeft(7, '0');
            int year = Convert.ToInt32(s.Substring(0, 4));
            int days = Convert.ToInt32(s.Substring(4));
            return new DateTime(year, 1, 1).AddDays(days - 1);
        }
        catch
        {
            return def;
        }
    }

    public static DateTime ParseDDMMYY(object o)
    {
        return ParseDDMMYY(o, DateTime.MinValue);
    }

    public static DateTime ParseDDMMYY(object o, DateTime def)
    {
        try
        {
            string s = SafeConvert.ToString(o);
            return DateTime.ParseExact(s.Trim().PadLeft(6, '0'), "ddMMyy", null);
        }
        catch (Exception)
        {
            return def;
        }
    }

    public static DateTime ParseYYYYMMDD(object o)
    {
        return ParseYYYYMMDD(o, DateTime.MinValue);
    }

    public static DateTime ParseYYYYMMDD(object o, DateTime def)
    {
        try
        {
            string s = SafeConvert.ToString(o);
            return DateTime.ParseExact(s.Trim().PadLeft(8, '0'), "yyyyMMdd", null);
        }
        catch (Exception)
        {
            return def;
        }
    }

    public static DateTime ParseMMDDYYYY(object o)
    {
        return ParseMMDDYYYY(o, DateTime.MinValue);
    }

    public static DateTime ParseMMDDYYYY(object o, DateTime def)
    {
        try
        {
            string s = SafeConvert.ToString(o);
            return DateTime.ParseExact(s.Trim().PadLeft(8, '0'), "MMddyyyy", null);
        }
        catch (Exception)
        {
            return def;
        }
    }

    public static DateTime ParseMMDDYYYYHH24MISS(object o)
    {
        return ParseMMDDYYYYHH24MISS(o, DateTime.MinValue);
    }

    public static DateTime ParseMMDDYYYYHH24MISS(object o, DateTime def)
    {
        try
        {
            string s = SafeConvert.ToString(o);
            return DateTime.ParseExact(s.Trim().PadLeft(14, '0'), "MMddyyyyHHmmss", null);
        }
        catch (Exception)
        {
            return def;
        }
    }

    public static DateTime ConvertFromUnixTimestamp(double timestamp)
    {
        DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0);
        return origin.AddSeconds(timestamp);
    }


    public static double ConvertToUnixTimestamp(DateTime date)
    {
        DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0);
        TimeSpan diff = date - origin;
        return Math.Floor(diff.TotalSeconds);
    }
}
