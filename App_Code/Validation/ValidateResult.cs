using System;

public struct ValidateResult
{
    private int code;
    private string message;
    private bool validExrate;

    public ValidateResult(int code)
        : this(code, String.Empty, true)
    {
    }

    public ValidateResult(int code, string message)
        : this(code, message, true)
    {
    }

    public ValidateResult(int code, string message, bool validExrate)
    {
        this.code = code;
        this.message = message;
        this.validExrate = validExrate;
    }

    public bool Success
    {
        get { return code == 0; }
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
    public bool ValidExrate
    {
        get { return validExrate; }
        set { validExrate = value; }
    }
}
