using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SEngine;

public class DeviceInfo
{
	public static string GetDeviceInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Model: ").AppendLine(GetDeviceModel());
		stringBuilder.Append("OS: ").AppendLine(GetDeviceOSVersion());
		return stringBuilder.ToString();
	}

	public static string GetDeviceModel()
	{
		return Capitalize(Environment.MachineName);
	}

	internal static string Capitalize(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		char[] array = str.ToCharArray();
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		char[] array2 = array;
		foreach (char c in array2)
		{
			if (flag && char.IsLetter(c))
			{
				stringBuilder.Append(char.ToUpper(c));
				flag = false;
				continue;
			}
			if (char.IsWhiteSpace(c))
			{
				flag = true;
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	public static string GetDeviceOSVersion()
	{
		return RuntimeInformation.OSDescription + " " + Environment.OSVersion.Version;
	}
}
