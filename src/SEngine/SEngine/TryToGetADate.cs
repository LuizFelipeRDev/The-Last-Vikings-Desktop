using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SEngine;

public class TryToGetADate
{
	private static int g_totalTries = 0;

	private static List<string> IpList = null;

	private static int CountOfIPSParsed = 0;

	private static string LastLamdaStringReturned = "";

	public static int Count => g_totalTries;

	private DateTime StringToDateTime(string str_YYYYMMDDHHmmss)
	{
		if (str_YYYYMMDDHHmmss != "")
		{
			int year = Convert.ToInt32(str_YYYYMMDDHHmmss.Substring(0, 4));
			int month = Convert.ToInt32(str_YYYYMMDDHHmmss.Substring(4, 2));
			int day = Convert.ToInt32(str_YYYYMMDDHHmmss.Substring(6, 2));
			int hour = Convert.ToInt32(str_YYYYMMDDHHmmss.Substring(8, 2));
			int minute = Convert.ToInt32(str_YYYYMMDDHHmmss.Substring(10, 2));
			int second = Convert.ToInt32(str_YYYYMMDDHHmmss.Substring(12, 2));
			return new DateTime(year, month, day, hour, minute, second);
		}
		return DateTime.UtcNow;
	}

	public TryToGetADate(MyDelegates.WWWDateTimeCallback _responseCallback)
	{
		TryToGetADate tryToGetADate = this;
		g_totalTries++;
		Task task = new Task(delegate
		{
			string aDate = GetADate();
			if (string.IsNullOrEmpty(aDate))
			{
				_responseCallback("Error: No internet connection or server down", DateTime.UtcNow);
				return;
			}
			try
			{
				DateTime dateTime = tryToGetADate.StringToDateTime(aDate);
				_responseCallback(string.Empty, dateTime);
			}
			catch (Exception)
			{
				_responseCallback("Malformed datetime string", DateTime.UtcNow);
			}
		});
		task.Start();
	}

	public TryToGetADate(MyDelegates.WWWDateTimeCallback _responseCallback, bool Lamda)
	{
		g_totalTries++;
		Task task = new Task(delegate
		{
			bool outGotADate = false;
			DateTime aDateFromLamda = GetADateFromLamda(out outGotADate);
			if (!outGotADate)
			{
				_responseCallback("Failed to get a datetime string from lamda", DateTime.UtcNow);
				return;
			}
			try
			{
				_responseCallback(string.Empty, aDateFromLamda);
			}
			catch (Exception)
			{
			}
		});
		task.Start();
	}

	private static string GetADate()
	{
		CountOfIPSParsed = 0;
		if (IpList == null)
		{
			IpList = new List<string>();
			IpList.Add("64.90.182.55");
			IpList.Add("96.47.67.105");
			IpList.Add("165.193.126.229");
			IpList.Add("206.246.122.250");
			IpList.Add("216.171.112.36");
			IpList.Add("129.6.15.28");
			IpList.Add("129.6.15.29");
			IpList.Add("129.6.15.30");
			IpList.Add("64.236.96.53");
			IpList.Add("98.175.203.200");
			IpList.Add("64.250.177.145");
			IpList.Add("129.6.15.30");
			IpList.Add("216.171.120.36");
			IpList.Add("96.226.242.9");
			IpList.Add("50.245.103.198");
			IpList.Add("64.113.32.5");
			IpList.Add("66.219.116.140");
			IpList.Add("216.229.0.179");
			IpList.Add("24.56.178.140");
			IpList.Add("12.10.191.251");
			IpList.Add("132.163.4.101");
			IpList.Add("132.163.4.102");
			IpList.Add("132.163.4.103");
		}
		CountOfIPSParsed = IpList.Count;
		return TryGetADateFromRoundRobin();
	}

	public static string GetLastLamdaRawStringOutput()
	{
		return LastLamdaStringReturned;
	}

	public static DateTime GetADateFromLamda(out bool outGotADate)
	{
		LastLamdaStringReturned = "no_response";
		try
		{
			string requestUriString = "https://ndsufu9waj.execute-api.us-west-2.amazonaws.com/Live";
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			outGotADate = false;
			using StreamReader streamReader = new StreamReader(responseStream, detectEncodingFromByteOrderMarks: true);
			string text = streamReader.ReadLine();
			streamReader.Close();
			if (text == "" || text == null)
			{
				LastLamdaStringReturned = text;
				outGotADate = false;
				return default(DateTime);
			}
			text = (LastLamdaStringReturned = text.Substring(1, text.Length - 2));
			if (DateTime.TryParseExact(text, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				Console.WriteLine("[DATETIME] " + text + "--> " + result.ToString() + " DEVICEUTCNOW: " + DateTime.UtcNow);
				outGotADate = true;
				return result;
			}
			outGotADate = false;
			return default(DateTime);
		}
		catch (Exception ex)
		{
			Logger.Print("TryGetADate exception: " + ex.Message);
			outGotADate = false;
			return default(DateTime);
		}
	}

	private static string TryGetADateFromRoundRobin()
	{
		try
		{
			string hostNameOrAddress = "time.nist.gov";
			IPHostEntry hostEntry = Dns.GetHostEntry(hostNameOrAddress);
			IPAddress address = hostEntry.AddressList[0];
			EndPoint endPoint = new IPEndPoint(address, 13);
			Encoding encoding = new UTF8Encoding();
			using Socket socket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			IAsyncResult asyncResult = socket.BeginConnect(endPoint, null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne(3000, exitContext: true))
			{
				socket.Close();
				return "";
			}
			NetworkStream networkStream = new NetworkStream(socket);
			networkStream.ReadTimeout = 3000;
			using StreamReader streamReader = new StreamReader(networkStream, encoding, detectEncodingFromByteOrderMarks: true);
			streamReader.ReadLine();
			string text = streamReader.ReadLine();
			streamReader.Close();
			socket.Close();
			if (text == "" || text == null)
			{
				return "";
			}
			text = text.Substring(6, 17);
			text = text.Remove(2, 1);
			text = text.Remove(4, 1);
			text = text.Remove(6, 1);
			text = text.Remove(8, 1);
			text = text.Remove(10, 1);
			return "20" + text;
		}
		catch (Exception ex)
		{
			Logger.Print("TryGetADate exception: " + ex.Message);
			return "";
		}
	}

	private static string TryGetADate(List<string> ipList)
	{
		try
		{
			string ipString = ipList[--CountOfIPSParsed];
			EndPoint endPoint = new IPEndPoint(IPAddress.Parse(ipString), 13);
			Encoding encoding = new UTF8Encoding();
			using Socket socket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			IAsyncResult asyncResult = socket.BeginConnect(endPoint, null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne(3000, exitContext: true))
			{
				socket.Close();
				if (CountOfIPSParsed == 0)
				{
					return "";
				}
				return TryGetADate(ipList);
			}
			NetworkStream networkStream = new NetworkStream(socket);
			networkStream.ReadTimeout = 3000;
			using StreamReader streamReader = new StreamReader(networkStream, encoding, detectEncodingFromByteOrderMarks: true);
			streamReader.ReadLine();
			string text = streamReader.ReadLine();
			streamReader.Close();
			socket.Close();
			if (text == "" || text == null)
			{
				if (CountOfIPSParsed == 0)
				{
					return "";
				}
				return TryGetADate(ipList);
			}
			text = text.Substring(6, 17);
			text = text.Remove(2, 1);
			text = text.Remove(4, 1);
			text = text.Remove(6, 1);
			text = text.Remove(8, 1);
			text = text.Remove(10, 1);
			return "20" + text;
		}
		catch (Exception ex)
		{
			Logger.Print("TryGetADate exception: " + ex.Message);
			if (CountOfIPSParsed == 0)
			{
				return "";
			}
			return TryGetADate(ipList);
		}
	}
}
