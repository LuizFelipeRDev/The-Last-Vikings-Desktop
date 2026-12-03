using System;
using System.IO;
using System.Net;
using System.Text;

namespace Spring.Comms.HTTP;

public class HTTPRequest
{
	public static string Server = "http://ec2-54-68-61-39.us-west-2.compute.amazonaws.com/";

	public static string RequestType = "game";

	public static string Version = "v1";

	public string SendRequestSync(string inVersion, string inRequestHeader, string inRequestString, string inUserCommunicationKey)
	{
		HttpWebResponse httpWebResponse = null;
		StreamReader streamReader = null;
		string text = "";
		try
		{
			string requestUriString = Server + RequestType;
			WebRequest webRequest = WebRequest.Create(requestUriString);
			webRequest.Timeout = 80000;
			webRequest.Proxy = null;
			webRequest.Credentials = CredentialCache.DefaultCredentials;
			webRequest.Method = "POST";
			webRequest.ContentType = "application/x-www-form-urlencoded";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("V=" + Version + "&");
			stringBuilder.Append("PK=" + inUserCommunicationKey + "&");
			stringBuilder.Append("EReq=" + inRequestHeader + "&");
			stringBuilder.Append("EData=" + inRequestString);
			byte[] bytes = Encoding.ASCII.GetBytes(stringBuilder.ToString());
			webRequest.ContentLength = bytes.Length;
			Stream requestStream = webRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
			httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
			streamReader = new StreamReader(httpWebResponse.GetResponseStream());
			try
			{
				while (!streamReader.EndOfStream)
				{
					text += streamReader.ReadLine();
				}
			}
			catch
			{
			}
			httpWebResponse.Close();
			streamReader.Close();
			return text;
		}
		catch (Exception ex)
		{
			httpWebResponse?.Close();
			streamReader?.Close();
			throw ex;
		}
	}
}
