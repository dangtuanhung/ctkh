using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for HttpUtil
/// </summary>
public class HttpUtil
{

    private static string ACH_WS_URL = "";
    internal static bool ValidateServerCertificate(object sender, System.Security.Cryptography.X509Certificates.X509Certificate cert, X509Chain chain, SslPolicyErrors sslErr)
    {
        return true;
    }

    private static WebClient mWebClient = null;
    private static void InitWebClient()
    {
        if (mWebClient == null)
        {
            try
            {
                mWebClient = new WebClient();
                mWebClient.Headers[HttpRequestHeader.ContentType] = "application/json";
                mWebClient.Headers[HttpRequestHeader.Accept] = "application/json";
                mWebClient.Credentials = new NetworkCredential("User1", "1");
                string credential = Convert.ToBase64String(Encoding.ASCII.GetBytes("User1:1"));
                mWebClient.Headers[HttpRequestHeader.Authorization] = string.Format("Basic Auth {0}", credential);
                System.Net.ServicePointManager.Expect100Continue = true;
                System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                ServicePointManager.ServerCertificateValidationCallback = ValidateServerCertificate;
            }
            catch (Exception ex)
            {
                Logger.LogMessage("InitWebClient", "InitWebClient: " + ex.Message);
            }
        }
    }
    //public class WebClientEx : WebClient
    //{
    //    public int Timeout { get; set; };

    //    protected override WebRequest GetWebRequest(Uri address)
    //    {
    //        var request = base.GetWebRequest(address);
    //        request.Timeout = Timeout;
    //        return request;
    //    }
    //}
    public static RespGetName GetName(string BenAccount, string BenBank)
    {
        String IBFT_GW_URL = Convert.ToString(ConfigurationManager.AppSettings["IBFT_GW_URL"]);
        using (WebClientEx client = new WebClientEx())
        {
            try
            {
                ReqGetName req = new ReqGetName();

                req.account = BenAccount;
                req.bankInfo = BenBank;
                req.dbAccount = "";
                req.dbName = "";
                req.dbAddress = "";
                req.card = false;
                req.dbCard = false;
                req.token = false;
                req.systrace = Guid.NewGuid().ToString();
                req.termId = "00100006";
                req.inquiryType = "";
                req.channel = "CTKH";

                //client.Headers[HttpRequestHeader.ContentType] = "application/json";
                //client.Headers[HttpRequestHeader.Accept] = "application/json";
                ////client.Credentials = new NetworkCredential("User1", "1");
                //string credential = Convert.ToBase64String(Encoding.ASCII.GetBytes("User1:1"));
                //client.Headers[HttpRequestHeader.Authorization] = string.Format("Basic Auth {0}", credential);
                //string mxStr = JsonConvert.SerializeObject(req);
                //Logger.LogMessage("ABC",mxStr);

                client.Headers[HttpRequestHeader.ContentType] = "application/json";
                client.Headers[HttpRequestHeader.Accept] = "application/json";
                client.Credentials = new NetworkCredential("User1", "1");
                string credential = Convert.ToBase64String(Encoding.ASCII.GetBytes("User:1"));
                client.Headers[HttpRequestHeader.Authorization] = string.Format("Basic Auth {0}", credential);

                string mxStr = JsonConvert.SerializeObject(req);            

                System.Net.ServicePointManager.Expect100Continue = true;
                System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                ServicePointManager.ServerCertificateValidationCallback = ValidateServerCertificate;

                byte[] response = client.UploadData(IBFT_GW_URL, "POST", System.Text.Encoding.ASCII.GetBytes(mxStr));

                Logger.LogMessage("ABC","RESPONSE: " + response);

                RespGetName resp = JsonConvert.DeserializeObject<RespGetName>(System.Text.Encoding.ASCII.GetString(response));
                return resp;
                }
                catch (Exception ex)
                {
                    RespGetName resp = new RespGetName();
                    resp.code = "99";
                    resp.description = ex.Message;
                    return resp;
            }
        }
    }

    //private static bool ValidateServerCertificate(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
    //{
    //    return true;
    //}
}