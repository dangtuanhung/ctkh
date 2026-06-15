using System;
using System.IO;
using System.Web;

public static class TextLogger
{
    public static bool LogTextFile(string path, string text)
    {
        try
        {
            File.AppendAllText(path, text);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }
}
