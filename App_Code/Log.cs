using System;
using log4net;
using log4net.Config;

/// <summary>
/// Summary description for Common
/// </summary>
public class Log
{
    static Log()
    {
        XmlConfigurator.Configure();
    }

    public static ILog For(object LoggedObject)
    {
        if (LoggedObject != null)
            return For(LoggedObject.GetType());
        else
            return For(null);
    }

    public static ILog For(Type ObjectType)
    {
        if (ObjectType != null)
            return LogManager.GetLogger(ObjectType.Name);
        else
            return LogManager.GetLogger(string.Empty);
    }
}