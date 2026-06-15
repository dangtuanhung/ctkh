using System;
using System.IdentityModel.Tokens;
using System.IO;
using System.Text;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using log4net;

namespace Validation
{
    public static class SignatureValidator
    {
        private static ILog logRoot = LogManager.GetLogger("root");
        private const string PUBLIC_KEY_UNITELLER =
            "<RSAKeyValue><Modulus>6l9kvIVeUNd1FLXqTscEhhqH+vIJ9yhl5O5vULxDAV+t+Q6fNr/PxRkX4Nm2/MhvGOGjTzeOhtc1jcFFFbFWzfbH9Nda1MG0O4hT/xJP4xU3DUwZ/GH+jhAKWYPTjajFX5C4UDzzm12aZqjyJRU6wn3OHzGraTkDtUt/jJF0b3aby4dgWMTuHHl+j1JEDYXX4E0CUu2L81tE8FCgNflleuC9/GOpjuD9XjRuFqW730rGfdN33eBL0Kqpi5bmfYdQaHhnQ6HR1FXQmOCe7bXFBdI+gRXK7020jwS00rhxnCjYwWaK7dDiI4uFQTv8kK8QsLqvYqzR7hO+xDANI1H1Uw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        //Product
        private const string PUBLIC_KEY_TNMONEX =
            "<RSAKeyValue><Modulus>ttB/8h0K4pJsEgowtZE1I8AqtEfHwPCyHWgxbW5GysePor/6+JTakeGfv45FmICmSJ3JiXjYNQsxl+XI5HHi6a4cnlo0XxPwhpW4g/NG6ZF44CfgCYFA0s5zQSvF2TCFeo9HI4+9WZBYTeQPvUw0dLliV2+1CglmU0fOhXjYLtU=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        //Test
        //private const string PUBLIC_KEY_TNMONEX =
        //    "<RSAKeyValue><Modulus>1u7mHiQEN6X4n9N2Al8ELI8w1UFaxEuHHLLrL4QJsP2C+d7Ar1ar8k7HG8e6q5xd7tUx15RlMwG4cBYslKaamgavd5GCF5RhTB0iXC77hDFSm/nHzZM9Q1Wcb7/vg4rhFFjUI1uQHHVod0waCowxB4LMnqm9FxUjkROAGV8F13U=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string PUBLIC_KEY_XOOM =
            "MIIDqzCCApECCQD1XuxsYSqivTANBgkqhkiG9w0BAQUFADCBlTELMAkGA1UEBhMCVVMxCzAJBgNVBAgTAkNBMRYwFAYDVQQHEw1TYW4gRnJhbmNpc2NvMQ0wCwYDVQQKEwRYb29tMRowGAYDVQQLExFTb2Z0d2FyZSBFbmdpbmVlcjEVMBMGA1UEAxMMQmVuamFtaW4gTGl1MR8wHQYJKoZIhvcNAQkBFhBiZW4ubGl1QHhvb20uY29tMB4XDTE1MTExMjIwMjE1MloXDTE2MTExMTIwMjE1MlowgZUxCzAJBgNVBAYTAlVTMQswCQYDVQQIEwJDQTEWMBQGA1UEBxMNU2FuIEZyYW5jaXNjbzENMAsGA1UEChMEWG9vbTEaMBgGA1UECxMRU29mdHdhcmUgRW5naW5lZXIxFTATBgNVBAMTDEJlbmphbWluIExpdTEfMB0GCSqGSIb3DQEJARYQYmVuLmxpdUB4b29tLmNvbTCCASMwDQYJKoZIhvcNAQEBBQADggEQADCCAQsCggECAqaPykFpasNd6D779noGXmOJTRKjtYgi5EZbwlqS/xRUtvfYSK5I442+vX1jDY0btix2fNduQg4T7hLDSKLEGXZwKu5DNHCmHzYkF9XMdMW1I1QrXuXRCzhbe9v+99A9rGEGq19YPgO1fHu4wYOia9ieBSYsA0a+JD43DfmiZ/X3zvzNUkdwPHuRpb/ip4y70TpYZBSmjXWebBqJQL2cCwE+Doe34lKLBVAaNOPjablKhPmKQplWJmaZNTra8tB228386vOpHMQb+SrtdUipy7oLYyqXdXzbAYTT77CwN+shUitt97NSfHhtSQic89dTqnTvbfx1wl+Wm6fovd6TS707AgMBAAEwDQYJKoZIhvcNAQEFBQADggEDAAJUrZLKVgBEsa/hI/aOkLmxLTDUpM7GXq5Q4ybAfW90F5tScjn96KHId5mClgFWMbJJNyyH9e/KOXZqyabufIeLssgkTBVqegPYIDKcL6za4y7yP0wzIPbZb7HSvzZKNXML5jfXBdr+7Cig16DHzGfAcvHjNVl7S185OA6Pk1H4kuke/ca/yYPNUUV9pjsWGiTCSKdEW07IPmGqgPx/CUuDZh8psPiDPuCMHEPOnAbzlTgQVzq1J6EzrDYs9Hu4Y7PqBQ2v9SYvYx3sQkjn9rMS+H8el9RRG+yEDriyW0ZARDS1iw9gmVoBXAqvdpz77dkBaAOmojlSiL/pgvHjkaNBhQ==";
        private const string PUBLIC_KEY_MONEYPOLO =
            "<RSAKeyValue><Modulus>6zZthy7AN7eURCjqdaIEhRMLiGyNf2ctRymdS+pw7pwblVSl2GUBtCuGdd+z47K8RBK/pBK1Qn8U+Ut0kRlF4s7UaE+i1+U5iz32eESn1Wj113k4ClNbcmRsbXU+Fsf7sN80bmmfwQgJC5Yy8W11CcoaqWxispK1RVlqh8J4dz5z8DXUXNke2HC0P/3sh+lW6jjawM+VEmSyQsbsMV63h7aeLc2GB+Ivmpy0VZWm4nRrN/M6F/2AyQo6I79nfnDltOymIJwueZTYeXYfmtmAShYAcQ3XAYV9bPPn6zGxPoyY7uVIAPdJHEIXjOXcAHZ80X+fL2onH1vyqBDkJwabsw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string PUBLIC_KEY_PAY2HOME =
            "TODO";
        private const string PUBLIC_KEY_UNIDOS =
            "TODO";
        private const string PUBLIC_KEY_VCBR =
            "<RSAKeyValue><Modulus>elw3eD2zaLpo39EtTh8ifiwtUkC8KiKDQOsSjbQuL5fPdQvGx0KaSr5mia3nXBcDiV99fw2PqPpjxKKPRGEsDkl5pyOVJWNvtxt+UoegsaAQetyd52QQUTJm0pXfoBgnnD0uVQku8anP9b4kbTvjReC5OjiY6sVuIzisNj/DKzs=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string PUBLIC_KEY_VCBM = 
            "<RSAKeyValue><Modulus>1u7mHiQEN6X4n9N2Al8ELI8w1UFaxEuHHLLrL4QJsP2C+d7Ar1ar8k7HG8e6q5xd7tUx15RlMwG4cBYslKaamgavd5GCF5RhTB0iXC77hDFSm/nHzZM9Q1Wcb7/vg4rhFFjUI1uQHHVod0waCowxB4LMnqm9FxUjkROAGV8F13U=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string PUBLIC_KEY_BPR =
            "<RSAKeyValue><Modulus>AAAAB3NzaC1yc2EAAAABJQAAAQEAnyp6CkDOLUs9aBJ468qAd5I30PBMCy8FAkK3lcTXfAI5Ca8K9XOjq39xsPMLw4hwCN1g1KYpkLOQSwJ7iN78LFh16e52skSDGcQjWRRrQDLwKYZPyidWN/1QnOXkpCnaTh3+7OjsRC/U4iRKu5WAzJ04kHQqCg03+Sv7ZB9egfLTJR0vN0XocDMFsnsQXEqm1IK974ZoY8qER7607F2S97B+LWwXyq3m7nzNoz1bYPZGsaQlnYU/KcOWFdNVHyi7AqQnbXZMcG5NC2KLMYMRU6bJvpelV7OhpphW3te1WZiINHiM/fWars//jgeLzpDRts78/39T32YjlCAPO1o7KQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string PRIVATE_KEY_BPR =
            "MIICXAIBAAKBgQCuxrsmd/7hdxIEO/7/onju1SStSW8DUa9/0RKlBwB8Ri/wvpAEurTQPmGLZppw01cqYMiwFsU8SkaCQsRIFBLqWGYBCANygEzQTMg+ExiN+U7sXSTXWO6DvDMDss4nqlQBTbcJGPeOdZRXCCEdRb+Ewj+Oxixx2uki/AHgS189LwIDAQABAoGAS0bXJqt6QRvqy54Xp30P/zYYVPaS9OgC4ddn42JPqDcGwPciypar+CFWHBd2H3A3U85ZwdYc32nSUpp1NeJHfqbh9oPsGtYqKNUvqMOhrNQlejQBB4oCls4jyYiBvO2wEo9/PZg5bQW3cqExUlzNW7V9Jo6D2LVnrm3ePv808IkCQQDnSWT5DLj3s/wQB6BDTUeOyu07gjWZwnuYyM9jG+gVomWyIu6Y2qZW8aXv5Mvb6d+cp6v2Vl+2SBDBEus94yLdAkEAwXONvTBmF+IlQnPapWi5OfJSZH4F6Hj6SGmQOe++WRu3faImrSRXYYR/MHzJb5GjfRF6Y/+K+wZN+VaAxUshewJBAJGQmNNCVZvYlHkGQ7B4D+RoBV0hu1h1ldJ3+EZ5Rt1u4zB1WdOsMWqhFf3g8wkKrejrgog8nmqb+qd5n8LIlKUCQGKsIhvh1/FOtFqU5W2BYRkhdM01SqYtLtxIm/wxQRIKhSlb0AZ4humCv61nuQdjbdSZWagv7B/mM1d+u+fmTokCQB3ub3au+pCvbnPS3FK9MhTffpQq2jkI3c86uPPObmgn5W+8v3NlrWTkV2p0Gxf77MRtnBhHtpKQkm+P7eqyv9k=";
        private const string CERT_BPR =
            "MIIDCjCCAnOgAwIBAgIJAOFeRluRI8qJMA0GCSqGSIb3DQEBBQUAMIGdMQswCQYDVQQGEwJOTDEWMBQGA1UECAwNTm9vcmQtSG9sbGFuZDESMBAGA1UEBwwJQW1zdGVyZGFtMRAwDgYDVQQKDAdBQ01FIEJWMRYwFAYDVQQLDA1JVCBEZXBhcnRtZW50MRYwFAYDVQQDDA1NYXJpbyBNYWpjaWNhMSAwHgYJKoZIhvcNAQkBFhFzb21lZmFrZUBtYWlsLmNvbTAeFw0xMTAyMjUxMzQ2MjNaFw0xNDAzMDExMzQ2MjNaMIGdMQswCQYDVQQGEwJOTDEWMBQGA1UECAwNTm9vcmQtSG9sbGFuZDESMBAGA1UEBwwJQW1zdGVyZGFtMRAwDgYDVQQKDAdBQ01FIEJWMRYwFAYDVQQLDA1JVCBEZXBhcnRtZW50MRYwFAYDVQQDDA1NYXJpbyBNYWpjaWNhMSAwHgYJKoZIhvcNAQkBFhFzb21lZmFrZUBtYWlsLmNvbTCBnzANBgkqhkiG9w0BAQEFAAOBjQAwgYkCgYEArsa7Jnf+4XcSBDv+/6J47tUkrUlvA1Gvf9ESpQcAfEYv8L6QBLq00D5hi2aacNNXKmDIsBbFPEpGgkLESBQS6lhmAQgDcoBM0EzIPhMYjflO7F0k11jug7wzA7LOJ6pUAU23CRj3jnWUVwghHUW/hMI/jsYscdrpIvwB4EtfPS8CAwEAAaNQME4wHQYDVR0OBBYEFFsijF59wZPxBjtktA/er8wQ0S+nMB8GA1UdIwQYMBaAFFsijF59wZPxBjtktA/er8wQ0S+nMAwGA1UdEwQFMAMBAf8wDQYJKoZIhvcNAQEFBQADgYEAfUz7f+S6SMbp8QjVHod3wRwWtOFf9y5Zq8vW/4rj+OOoodW37zd+3TRBARNkf8c9DYQrxQmzLIbpAXIZKjESmXgDwBMYO0gte2jhpDZ+PuERTtbqA/HueKlVurkyCoiZD9XQMhzrixcqDv0rp2i5W3o/JDDuEmMY/dACaBOU7/4=";

        private const string PUBLIC_KEY_TFW =
                "WCvapHWRgD8Tumq63PH5b15BVSSW7L42Jsk+j2P1IFkMYuvnDH2r2IZP5FNKQwMva2tSFACDVLM3ZaKkZZI7+c6TAWfGVtxpyiBAvlF3QI5EjuVP5FKQ75hlfIqSBwUm"
            ;

        private static bool Verify_RSA_SHA1(RSACryptoServiceProvider rsa, string data, string signatureBase64)
        {
            try
            {
                // Hash the text            
                byte[] dataByteArray = UnicodeEncoding.UTF8.GetBytes(data);
                SHA1 sha = new SHA1CryptoServiceProvider();
                byte[] hash = sha.ComputeHash(dataByteArray);
                byte[] signature = System.Convert.FromBase64String(signatureBase64);

                // Verify the signature with the hash         
                return rsa.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), signature);
            }
            catch (Exception e)
            {
                Logger.LogException(e);
                return false;
            }
        }

        public static bool VerifyCertBase64(string data, string signatureBase64, string certBase64)
        {
            byte[] certByteArray = Convert.FromBase64String(certBase64);
            X509Certificate2 x509 = new X509Certificate2();
            x509.Import(certByteArray);
            RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)x509.PublicKey.Key;
            return Verify_RSA_SHA1(rsa, data, signatureBase64);
        }

        public static bool VerifyPublicKeyXML(string data, string signatureBase64, string publicKeyXML)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(publicKeyXML);
            //VerifyCert(data, signatureBase64, publicKeyXML);
            return Verify_RSA_SHA1(rsa, data, signatureBase64);
        }

        public static bool VerifyUniTeller(string data, string signatureBase64)
        {
            // Currently UniTeller checking is not deployed
            //return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_UNITELLER);
            return true;
        }

        // encoded OID sequence for  PKCS #1 rsaEncryption szOID_RSA_RSA = "1.2.840.113549.1.1.1"
        static readonly byte[] SeqOid = { 0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00 };
        public static void ExtractPublicKeyParameters(byte[] publicKey, out byte[] modulus, out byte[] exponent)
        {
            modulus = new byte[0];
            exponent = new byte[0];

            byte[] seq = new byte[15];

            // ---------  Set up stream to read the asn.1 encoded SubjectPublicKeyInfo blob  ------
            MemoryStream mem = new MemoryStream(publicKey);
            BinaryReader binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading
            byte bt = 0;
            ushort twobytes = 0;

            try
            {

                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                    binr.ReadByte();    //advance 1 byte
                else if (twobytes == 0x8230)
                    binr.ReadInt16();   //advance 2 bytes
                else
                    return;

                seq = binr.ReadBytes(15);       //read the Sequence OID
                if (!CompareBytearrays(seq, SeqOid))    //make sure Sequence for OID is correct
                    return;

                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8103) //data read as little endian order (actual data order for Bit String is 03 81)
                    binr.ReadByte();    //advance 1 byte
                else if (twobytes == 0x8203)
                    binr.ReadInt16();   //advance 2 bytes
                else
                    return;

                bt = binr.ReadByte();
                if (bt != 0x00)     //expect null byte next
                    return;

                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                    binr.ReadByte();    //advance 1 byte
                else if (twobytes == 0x8230)
                    binr.ReadInt16();   //advance 2 bytes
                else
                    return;

                twobytes = binr.ReadUInt16();
                byte lowbyte = 0x00;
                byte highbyte = 0x00;

                if (twobytes == 0x8102) //data read as little endian order (actual data order for Integer is 02 81)
                    lowbyte = binr.ReadByte();  // read next bytes which is bytes in modulus
                else if (twobytes == 0x8202)
                {
                    highbyte = binr.ReadByte(); //advance 2 bytes
                    lowbyte = binr.ReadByte();
                }
                else
                    return;
                byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };   //reverse byte order since asn.1 key uses big endian order
                int modsize = BitConverter.ToInt32(modint, 0);

                int firstbyte = binr.PeekChar();
                if (firstbyte == 0x00)
                {   //if first byte (highest order) of modulus is zero, don't include it
                    binr.ReadByte();    //skip this null byte
                    modsize -= 1;   //reduce modulus buffer size by 1
                }

                modulus = binr.ReadBytes(modsize);   //read the modulus bytes

                if (binr.ReadByte() != 0x02)            //expect an Integer for the exponent data
                    return;
                int expbytes = (int)binr.ReadByte();        // should only need one byte for actual exponent data (for all useful values)
                exponent = binr.ReadBytes(expbytes);
            }

            finally
            {
                binr.Close();
            }
        }
        public static void VerifyCert(string content, string sign, string pubKey)
        {
            Boolean verified = false;

            
            byte[] signature = Convert.FromBase64String(sign);
            byte[] publicKey = Convert.FromBase64String(pubKey);

            byte[] modulus;
            byte[] exponent;

            ExtractPublicKeyParameters(publicKey, out modulus, out exponent);

            byte[] data = Convert.FromBase64String(content);

            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                // Create parameters
                RSAParameters rsaParam = new RSAParameters();

                rsaParam.Modulus = modulus;
                rsaParam.Exponent = exponent;

                // Import public key
                rsa.ImportParameters(rsaParam);

                rsa.FromXmlString(pubKey);

                // Create signature verifier with the rsa key
                RSAPKCS1SignatureDeformatter signatureDeformatter = new RSAPKCS1SignatureDeformatter(rsa);

                // Set the hash algorithm to SHA256.
                signatureDeformatter.SetHashAlgorithm("SHA256");

                // Compute hash
                byte[] hash;
                using (SHA256 sha256 = SHA256.Create())
                {
                    hash = sha256.ComputeHash(data);
                }

                verified = signatureDeformatter.VerifySignature(hash, signature);
            }
        }
        private static bool CompareBytearrays(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;
            int i = 0;
            foreach (byte c in a)
            {
                if (c != b[i])
                    return false;
                i++;
            }
            return true;
        }
        //public static bool VerifyVCBR(string data, string signatureBase64)
        //{
        //    // Currently UniTeller checking is not deployed
        //    //return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_UNITELLER);
        //    return true;
        //}

        public static bool VerifyTNMonex(string data, string signatureBase64)
        {
            //tam thoi bo verify
            //return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_TNMONEX);
            return true;
        }

        public static bool VerifyXoom(string data, string signatureBase64)
        {
            return VerifyCertBase64(data, signatureBase64, PUBLIC_KEY_XOOM);
        }

        public static bool VerifyMoneyPolo(string data, string signatureBase64)
        {
            return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_MONEYPOLO);
        }

        public static bool VerifyPay2Home(string data, string signatureBase64)
        {
            return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_PAY2HOME);
        }

        public static bool VerifyUnidos(string data, string signatureBase64)
        {
            return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_UNIDOS);
        }
        public static bool VerifyVCBR(string data, string signatureBase64)
        {
            return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_VCBR);
            //return true;
        }
        public static bool VerifyBPR(string data, string signatureBase64)
        {
            //return signatureBase64.Equals(Crypto.CreateBase64RsaSha1Signature(data, CERT_BPR, PRIVATE_KEY_BPR));
            return true;
        }
        public static bool VerifyTFW(string data, string signatureBase64)
        {
            //return signatureBase64.Equals(Crypto.CreateBase64RsaSha1Signature(data, CERT_BPR, PRIVATE_KEY_BPR));
            return true;
        }
        public static bool VerifyVCBM(string data, string signatureBase64)
        {
            //return VerifyPublicKeyXML(data, signatureBase64, PUBLIC_KEY_VCBM);
            return true;
        }

        public static bool VerifySignature(CreateTxRequest request, string concatData)
        {
            if (request.IsUniTeller())
                return VerifyUniTeller(concatData, request.Signature);
            else if (request.IsTNMonex())
                return VerifyTNMonex(concatData, request.Signature);
            else if (request.IsXoom())
                return VerifyXoom(concatData, request.Signature);
            else if (request.IsMoneyPolo())
                return VerifyMoneyPolo(concatData, request.Signature);
            else if (request.IsPay2Home())
                return VerifyPay2Home(concatData, request.Signature);
            else if (request.IsUnidos())
                return VerifyUnidos(concatData, request.Signature);
            else if (request.IsVCBR())
                return VerifyVCBR(concatData, request.Signature);
            else if (request.IsVCBM())
                return VerifyVCBM(concatData, request.Signature);
            else if (request.IsBPR())
                return VerifyBPR(concatData, request.Signature);
            else if (request.IsTFW())
                return VerifyTFW(concatData, request.Signature);
            else
                return true;
        }

        public static bool VerifySignature(CreateTxRequest request)
        {
            string concatData = ConcatRequestV206(request);
            bool validSignature = VerifySignature(request, concatData);
            if (validSignature) return true;

            // Check old format
            concatData = ConcatRequestV205(request);
            validSignature = VerifySignature(request, concatData);
            if (validSignature) return true;

            // Check old format
            concatData = ConcatRequestV204(request);
            validSignature = VerifySignature(request, concatData);
            if (validSignature) return true;

            // Check old format
            concatData = ConcatRequest(request);
            validSignature = VerifySignature(request, concatData);
            return validSignature;
        }

        public static ValidateResult ValidateSignature(CreateTxRequest request)
        {
            try
            {
                bool validSignature = VerifySignature(request);
                if (validSignature)
                    return new ValidateResult(0, "Signature verification successful!");
                else
                    return new ValidateResult(1, "Signature verification failed!");
            }
            catch (Exception e)
            {
                Logger.LogException(e);
                return new ValidateResult(9, "Temporary system failure, try again!");
            }
        }

        public static string ConcatRequest(CreateTxRequest request)
        {
            if (request == null) return null;
            string format = "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|{18}|{19}|{20}|{21}|{22}|{23}|{24}|{25}|{26}";
            return String.Format(format,
                request.TxIdentifier, request.CorrespondentRefNumber,
                request.OriginalAmount, request.OriginalCurrency, request.PaymentAmount, request.PaymentCurrency,
                request.PaymentCountry, request.PaymentType, request.PaymentLocation,
                request.AccountNumber, request.AccountType, request.PayingAgentBranchCode,
                request.BeneFirstName, request.BeneMidName, request.BeneLastName, request.BeneSecondLastName,
                request.BeneAddress1, request.BeneAddress2, request.BeneCity, request.BeneState,
                request.BeneCountry, request.BenePostalCode, request.BenePhone,
                request.SenderFirstName, request.SenderMidName, request.SenderLastName, request.SenderSecondLastName);
        }

        public static string ConcatRequestV204(CreateTxRequest request)
        {
            if (request == null) return null;
            string[] data = new string[]
            {
                request.TxIdentifier, request.CorrespondentRefNumber,
                request.OriginalAmount, request.OriginalCurrency, request.PaymentAmount, request.PaymentCurrency,
                request.PaymentCountry, request.PaymentType, request.PaymentLocation,
                request.AccountNumber, request.AccountType, request.PayingAgentBranchCode,
                request.BeneFirstName, request.BeneMidName, request.BeneLastName, request.BeneSecondLastName,
                request.BeneAddress1, request.BeneAddress2, request.BeneCity, request.BeneState,
                request.BeneCountry, request.BenePostalCode, request.BenePhone,
                request.SenderFirstName, request.SenderMidName, request.SenderLastName, request.SenderSecondLastName
            };
            return String.Join("|", data);
        }

        public static string ConcatRequestV205(CreateTxRequest request)
        {
            if (request == null) return null;
            string[] data = new string[]
            {
                request.TxIdentifier, request.CorrespondentRefNumber,
                request.OriginalAmount, request.OriginalCurrency, request.PaymentAmount, request.PaymentCurrency,
                request.PaymentCountry, request.PaymentType, request.PaymentLocation,
                request.AccountNumber, request.AccountType, request.PayingAgentBranchCode, request.Content,
                request.BeneFirstName, request.BeneMidName, request.BeneLastName, request.BeneSecondLastName,
                request.BeneAddress1, request.BeneAddress2, request.BeneCity, request.BeneState,
                request.BeneCountry, request.BenePostalCode, request.BenePhone,
                request.BeneIdentificationNumber, request.BeneBankCode, request.BeneBankName,
                request.SenderFirstName, request.SenderMidName, request.SenderLastName, request.SenderSecondLastName,
                request.Reserved1, request.Reserved2, request.Reserved3, request.DeliveryPartnerCode
            };
            return String.Join("|", data);
        }

        public static string ConcatRequestV206(CreateTxRequest request)
        {
            if (request == null) return null;
            string[] data = new string[]
            {
                request.TxIdentifier, request.CorrespondentRefNumber,
                request.OriginalAmount, request.OriginalCurrency, request.PaymentAmount, request.PaymentCurrency,
                request.PaymentCountry, request.PaymentType, request.PaymentLocation,
                request.AccountNumber, request.AccountType, request.PayingAgentBranchCode, request.Content,
                request.BeneFirstName, request.BeneMidName, request.BeneLastName, request.BeneSecondLastName,
                request.BeneAddress1, request.BeneAddress2, request.BeneCity, request.BeneState,
                request.BeneCountry, request.BenePostalCode, request.BenePhone,
                request.BeneIdentificationNumber, request.BeneBankCode, request.BeneBankName,
                request.Bene2FirstName, request.Bene2MidName, request.Bene2LastName, request.Bene2SecondLastName, request.Bene2Phone,
                request.SenderFirstName, request.SenderMidName, request.SenderLastName, request.SenderSecondLastName,
                request.Reserved1, request.Reserved2, request.Reserved3, request.DeliveryPartnerCode
            };
            return String.Join("|", data);
        }

        public static void CheckSignature(CreateTxRequest request)
        {
            try
            {
                string concatData = ConcatRequestV206(request);
                bool validSignature = VerifySignature(request);
                if (!validSignature)
                    throw new SignatureException(concatData);
            }
            catch (Exception e)
            {
                logRoot.Info(e);
                throw new TemporaryException(e.Message);
            }
        }
    }
}
