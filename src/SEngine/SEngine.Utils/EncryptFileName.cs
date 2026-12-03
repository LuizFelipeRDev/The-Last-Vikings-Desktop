using System;

namespace SEngine.Utils;

internal static class EncryptFileName
{
	public static string Encrypt(string _originalName)
	{
		string text = string.Empty;
		foreach (char value in _originalName)
		{
			text += Convert.ToInt64(value);
			text += "-";
		}
		return text;
	}

	public static string Decrypt(string _encryptedName)
	{
		string text = string.Empty;
		string[] array = _encryptedName.Split(new string[1] { "-" }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string s in array2)
		{
			long value = long.Parse(s);
			text += Convert.ToChar(value);
		}
		return text;
	}
}
