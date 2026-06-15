using System;
using System.Net;
/// <summary>
/// Summary description for WebClientEx
/// </summary>
public class WebClientEx : System.Net.WebClient
{    
    public int Timeout { get; set; } 

    protected override WebRequest GetWebRequest(Uri address)
    {
        var request = base.GetWebRequest(address);
        request.Timeout = 40000;
        return request;
    }
    
}