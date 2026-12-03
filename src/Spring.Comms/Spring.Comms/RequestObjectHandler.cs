using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Spring.Comms.Errors;
using Spring.Comms.Request;
using Spring.Comms.TCP;
using Spring.Comms.Utils;

namespace Spring.Comms;

internal class RequestObjectHandler
{
	public static string Server = "http://ec2-54-68-61-39.us-west-2.compute.amazonaws.com/";

	public static string RequestType = "game";

	public static string Version = "v1";

	private SpringCommManager SpringCommManager;

	private TCPManager TcpManager;

	public RequestObjectHandler(SpringCommManager inSpringCommManager, TCPManager inManager, bool inPump = true)
	{
		SpringCommManager = inSpringCommManager;
		TcpManager = inManager;
	}

	public void FireRequest<T>(DataPacketClient inReq, ClientResponseHandler<T> inHandler, bool inPump = true)
	{
		DoFireRequest(inReq, null, inHandler, inPump);
	}

	public void FireRequest<T>(DataPacketClient inReq, RequestProcessed funcToCall, bool inPump = true)
	{
		DoFireRequest<T>(inReq, funcToCall, null, inPump);
	}

	public void FireRequest<T>(DataPacket inReq, ClientResponseHandler<T> inHandler, bool inPump = true)
	{
		DoFireRequest(inReq, null, inHandler, inPump);
	}

	public void FireRequest<T>(DataPacket inReq, RequestProcessed funcToCall, bool inPump = true)
	{
		DoFireRequest<T>(inReq, funcToCall, null, inPump);
	}

	private void DoFireRequest<T>(DataPacket inReq, RequestProcessed funcToCall = null, ClientResponseHandler<T> inHandler = null, bool inPump = true)
	{
		string text = "";
		string text2 = "";
		RijndaelManaged rijndaelManaged = null;
		try
		{
			string text3 = inReq.GetType().Name.ToString();
			byte[] inPassword;
			if (text3 == "SessionFinalizeRequest")
			{
				SessionFinalizeRequest sessionFinalizeRequest = (SessionFinalizeRequest)inReq;
				SpringCommManager.CommunicationHashKey = sessionFinalizeRequest.CSPK;
				SpringCommManager.UserRijin = StringCipher.GetRijndaelManaged(SpringCommManager.CommunicationHashKey, ref SpringCommManager.UserRijinHashKey);
				SpringCommManager.PushProcessManager.HashRignKey = SpringCommManager.UserRijinHashKey;
				SpringCommManager.PushProcessManager.HashRijn = SpringCommManager.UserRijin;
				sessionFinalizeRequest.Encrypt(SpringCommManager.USessMod, SpringCommManager.USessPubKey);
				SpringCommManager.UserCommunicationHashKey = SpringCommManager.GeneralUserHashKey;
				rijndaelManaged = SpringCommManager.GeneralRijin;
				inPassword = SpringCommManager.GeneralRijinHashKey;
			}
			else if (text3 == "Session")
			{
				Session session = (Session)inReq;
				SpringCommManager.UserCommunicationHashKey = SpringCommManager.GeneralUserHashKey;
				SpringCommManager.UserCommunicationKey = session.SCOMMKEY;
				rijndaelManaged = SpringCommManager.GeneralRijin;
				inPassword = SpringCommManager.GeneralRijinHashKey;
			}
			else
			{
				rijndaelManaged = SpringCommManager.UserRijin;
				inPassword = SpringCommManager.UserRijinHashKey;
			}
			EntryHandler.Singleton.SerializeJSON(inReq);
			string text4 = StringCipher.Encrypt(inReq.EncodedData, rijndaelManaged, ref inPassword);
			string inRequestString = text4;
			string text5 = Server + RequestType;
			TCPRequest request = TcpManager.GetRequest();
			text2 = request.SendRequestSync(Version, text3, inRequestString, SpringCommManager.UserCommunicationKey);
			DefaultResponse defaultResponse = JsonConvert.DeserializeObject<DefaultResponse>(text2);
			text2 = defaultResponse.Res;
			text = StringCipher.Decrypt(text2, rijndaelManaged, ref inPassword);
			text = text.Replace("\0", "");
			if (ErrorDataPacket.IsErrorDataPacket(text))
			{
				throw new Exception();
			}
			T val = JsonConvert.DeserializeObject<T>(text, new JsonSerializerSettings
			{
				Error = delegate
				{
					throw new Exception();
				}
			});
			HandlePostInternalCatches(text3, text);
			if (funcToCall != null)
			{
				if (!inPump)
				{
					funcToCall(val);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, val);
				}
			}
			else
			{
				inHandler?.HandleResponse(val);
			}
			if (val == null)
			{
				if (!inPump)
				{
					funcToCall(val);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, val);
				}
			}
		}
		catch (ErrorDataPacketException ex)
		{
			if (funcToCall != null)
			{
				if (!inPump)
				{
					funcToCall(ex.EDP);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, ex.EDP);
				}
			}
			else
			{
				inHandler?.HandleFailedResponse(ex.EDP);
			}
		}
		catch (Exception ex2)
		{
			ErrorDataPacket errorDataPacket = null;
			if (text2 != "")
			{
				text = StringCipher.Decrypt(text2, SpringCommManager.GeneralRijin, ref SpringCommManager.GeneralRijinHashKey);
				text = text.Replace("\0", "");
				try
				{
					errorDataPacket = JsonConvert.DeserializeObject<ErrorDataPacket>(text);
				}
				catch
				{
					errorDataPacket = null;
				}
			}
			else
			{
				try
				{
					errorDataPacket = new ErrorDataPacket();
					errorDataPacket.MsgHeadStacks.Add("INTERNAL_REQUEST_FAILED");
					errorDataPacket.MsgBodyStacks.Add(ex2.Message);
					errorDataPacket.ErrorPayload = 0;
				}
				catch
				{
					errorDataPacket = null;
				}
			}
			if (funcToCall != null)
			{
				if (!inPump)
				{
					funcToCall(errorDataPacket);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, errorDataPacket);
				}
			}
			else
			{
				inHandler?.HandleFailedResponse(errorDataPacket);
			}
		}
	}

	private void DoFireRequest<T>(DataPacketClient inReq, RequestProcessed funcToCall = null, ClientResponseHandler<T> inHandler = null, bool inPump = true)
	{
		HttpWebResponse httpWebResponse = null;
		StreamReader streamReader = null;
		string text = "";
		string text2 = "";
		try
		{
			string text3 = inReq.GetType().Name.ToString();
			inReq.SerializeJSON();
			string text4 = StringCipher.Encrypt(inReq.EncodedData, SpringCommManager.UserCommunicationHashKey);
			text4 = text4.Replace("/", ".");
			text4 = text4.Replace("+", "@");
			string text5 = text4;
			string requestUriString = Server + RequestType;
			WebRequest webRequest = WebRequest.Create(requestUriString);
			webRequest.Timeout = 10000;
			webRequest.Proxy = null;
			webRequest.Credentials = CredentialCache.DefaultCredentials;
			webRequest.Method = "POST";
			webRequest.ContentType = "application/x-www-form-urlencoded";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("V=" + Version + "&");
			stringBuilder.Append("PK=" + SpringCommManager.UserCommunicationKey + "&");
			stringBuilder.Append("EReq=" + text3 + "&");
			stringBuilder.Append("EData=" + text5);
			byte[] bytes = Encoding.ASCII.GetBytes(stringBuilder.ToString());
			webRequest.ContentLength = bytes.Length;
			Stream requestStream = webRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
			httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
			streamReader = new StreamReader(httpWebResponse.GetResponseStream());
			text2 = streamReader.ReadToEnd();
			DefaultResponse defaultResponse = JsonConvert.DeserializeObject<DefaultResponse>(text2);
			defaultResponse.Res = defaultResponse.Res.Replace(".", "/");
			defaultResponse.Res = defaultResponse.Res.Replace("@", "+");
			text2 = defaultResponse.Res;
			HandlePreInternalCatches(text3);
			text = StringCipher.Decrypt(text2, SpringCommManager.UserCommunicationHashKey);
			T val = JsonConvert.DeserializeObject<T>(text, new JsonSerializerSettings
			{
				Error = delegate
				{
					throw new Exception();
				}
			});
			HandlePostInternalCatches(text3, text);
			httpWebResponse.Close();
			streamReader.Close();
			if (funcToCall != null)
			{
				if (!inPump)
				{
					funcToCall(val);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, val);
				}
			}
			else
			{
				inHandler?.HandleResponse(val);
			}
			if (val == null)
			{
				if (!inPump)
				{
					funcToCall(val);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, val);
				}
			}
		}
		catch (ErrorDataPacketException ex)
		{
			if (funcToCall != null)
			{
				if (!inPump)
				{
					funcToCall(ex.EDP);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, ex.EDP);
				}
			}
			else
			{
				inHandler?.HandleFailedResponse(ex.EDP);
			}
		}
		catch (Exception ex2)
		{
			httpWebResponse?.Close();
			streamReader?.Close();
			ErrorDataPacket errorDataPacket = null;
			if (text2 != "")
			{
				text = StringCipher.Decrypt(text2, SpringCommManager.GeneralUserHashKey);
				text = text.Remove(0, 4);
				try
				{
					errorDataPacket = JsonConvert.DeserializeObject<ErrorDataPacket>(text);
				}
				catch
				{
					errorDataPacket = null;
				}
			}
			else
			{
				try
				{
					errorDataPacket = new ErrorDataPacket();
					errorDataPacket.MsgHeadStacks.Add("REQUEST_FAILED");
					errorDataPacket.MsgBodyStacks.Add(ex2.Message);
				}
				catch
				{
					errorDataPacket = null;
				}
			}
			if (funcToCall != null)
			{
				if (!inPump)
				{
					funcToCall(errorDataPacket);
				}
				else
				{
					SpringCommManager.PumpMGR().AddEventToCall(funcToCall, errorDataPacket);
				}
			}
			else
			{
				inHandler?.HandleFailedResponse(errorDataPacket);
			}
		}
	}

	public void HandlePreInternalCatches(string typeString)
	{
		if (typeString == "Login")
		{
			SpringCommManager.UserCommunicationHashKey = SpringCommManager.CommunicationHashKey;
		}
	}

	public void HandlePostInternalCatches(string typeString, string decodedString)
	{
		if (typeString == "Session")
		{
			SessionResponse sessionResponse = JsonConvert.DeserializeObject<SessionResponse>(decodedString);
			SpringCommManager.USessMod = sessionResponse.SMO;
			SpringCommManager.USessPubKey = sessionResponse.SEX;
		}
		else if (typeString == "SessionFinalizeRequest")
		{
			SpringCommManager.UserCommunicationHashKey = SpringCommManager.CommunicationHashKey;
		}
	}
}
