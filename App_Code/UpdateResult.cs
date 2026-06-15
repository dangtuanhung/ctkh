using System;

public struct UpdateResult
{
    public const int SUCCESSFUL = 0;
    private int code;
    private string message;
    private DateTime hostDate;

    public UpdateResult(int code)
        : this(code, String.Empty, DateTime.Today)
    {
    }

    public UpdateResult(int code, string message)
        : this(code, message, DateTime.Today)
    {
    }

    public UpdateResult(int code, string message, DateTime hostDate)
    {
        this.code = code;
        this.message = message;
        this.hostDate = hostDate;
    }

    public bool Success
    {
        get { return code == SUCCESSFUL; }
    }

    public int Code
    {
        get { return code; }
        set { code = value; }
    }

    public string Message
    {
        get { return message; }
        set { message = value; }
    }

    public DateTime HostDate
    {
        get { return hostDate; }
        set { hostDate = value; }
    }
}
