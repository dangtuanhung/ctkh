using System;

public class UTResponse
{
    private string responseCode;
    private string responseString;

    public UTResponse()
	{
		
	}

    public string ResponseCode
    {
        get { return this.responseCode; }
        set { this.responseCode = value; }
    }

    public string ResponseString
    {
        get { return this.responseString; }
        set { this.responseString = value; }
    }
}
