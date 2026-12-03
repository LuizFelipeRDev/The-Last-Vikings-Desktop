using System;
using System.Diagnostics;
using System.Text;

namespace SEngine;

public class Email_Sender
{
	public static void SendEmail(string Heading, string TextBody, string EmailAddress, object activity = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(TextBody);
		stringBuilder.AppendLine(DeviceInfo.GetDeviceInfo());
		try
		{
			string url = "mailto:" + Uri.EscapeDataString(EmailAddress)
				+ "?subject=" + Uri.EscapeDataString(Heading)
				+ "&body=" + Uri.EscapeDataString(stringBuilder.ToString());
			Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
		}
		catch (Exception ex)
		{
			Logger.Print("SendEmail failed: " + ex.Message);
		}
	}
}
