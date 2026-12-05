using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SEngine.Utils;

public static class StringCipher
{
	private const string initVector = "kh34lybfg897mhb4";

	private const int keysize = 256;

	public static string Encrypt(string plainText, string passPhrase)
	{
		byte[] bytes = Encoding.UTF8.GetBytes("kh34lybfg897mhb4");
		byte[] bytes2 = Encoding.UTF8.GetBytes(plainText);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(passPhrase, null);
		byte[] bytes3 = passwordDeriveBytes.GetBytes(32);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Mode = CipherMode.CBC;
		ICryptoTransform transform = rijndaelManaged.CreateEncryptor(bytes3, bytes);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		cryptoStream.Write(bytes2, 0, bytes2.Length);
		cryptoStream.FlushFinalBlock();
		byte[] inArray = memoryStream.ToArray();
		memoryStream.Close();
		cryptoStream.Close();
		return Convert.ToBase64String(inArray);
	}

	public static string Decrypt(string cipherText, string passPhrase)
	{
		byte[] bytes = Encoding.ASCII.GetBytes("kh34lybfg897mhb4");
		byte[] array = Convert.FromBase64String(cipherText);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(passPhrase, null);
		byte[] bytes2 = passwordDeriveBytes.GetBytes(32);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Mode = CipherMode.CBC;
		ICryptoTransform transform = rijndaelManaged.CreateDecryptor(bytes2, bytes);
		using MemoryStream memoryStream = new MemoryStream(array);
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
		// CryptoStream.Read is allowed to return fewer bytes than requested.
		// The original Android code read once and happened to get everything;
		// on .NET 8 a single Read can truncate the save, which makes the
		// player fail to load and start a new game over the existing file.
		using MemoryStream output = new MemoryStream();
		cryptoStream.CopyTo(output);
		byte[] array2 = output.ToArray();
		return Encoding.UTF8.GetString(array2);
	}
}
