using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Spring.Comms.Utils;

/// <summary>
/// Legacy packet cipher used by the original Android build. It used Rijndael
/// with a 256-bit block size, which is not supported by .NET Core / .NET 5+.
/// The block size is now the only supported value (128 bits). This only
/// affects the online protocol, which is not available in the desktop port.
/// </summary>
public static class StringCipher
{
	private const string initVector = "kh34lybfg897mhb4120t89u2fg897mhb";

	// IV must match the cipher block size (16 bytes on .NET Core).
	private static byte[] initVectorBytes = Encoding.UTF8.GetBytes("kh34lybfg897mhb4");

	private static byte[] plainSalt = Encoding.UTF8.GetBytes("MyDamnSalt");

	private const int keysize = 256;

	public static string Encrypt(string encryptingText, string passPhrase)
	{
		byte[] bytes = Encoding.UTF8.GetBytes("kh34lybfg897mhb4");
		byte[] bytes2 = Encoding.UTF8.GetBytes(encryptingText);
		byte[] bytes3 = Encoding.UTF8.GetBytes(passPhrase);
		byte[] bytes4 = Encoding.UTF8.GetBytes("MyDamnSalt");
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(bytes3, bytes4, 4096);
		byte[] bytes5 = rfc2898DeriveBytes.GetBytes(32);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.Mode = CipherMode.CBC;
		ICryptoTransform transform = rijndaelManaged.CreateEncryptor(bytes5, bytes);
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
		byte[] bytes2 = Encoding.UTF8.GetBytes(passPhrase);
		byte[] bytes3 = Encoding.UTF8.GetBytes("MyDamnSalt");
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(bytes2, bytes3, 4096);
		byte[] bytes4 = rfc2898DeriveBytes.GetBytes(32);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		ICryptoTransform transform = rijndaelManaged.CreateDecryptor(bytes4, bytes);
		MemoryStream memoryStream = new MemoryStream(array);
		CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
		byte[] array2 = new byte[array.Length];
		int count = cryptoStream.Read(array2, 0, array2.Length);
		memoryStream.Close();
		cryptoStream.Close();
		string text = Encoding.UTF8.GetString(array2, 0, count);
		return text.Replace("\0", "");
	}

	public static RijndaelManaged GetRijndaelManaged(string inCommunicationKey, ref byte[] inPassword)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(inCommunicationKey);
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(bytes, plainSalt, 4096);
		inPassword = rfc2898DeriveBytes.GetBytes(32);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		return rijndaelManaged;
	}

	public static string Encrypt(string encryptingText, RijndaelManaged inRijn, ref byte[] inPassword)
	{
		ICryptoTransform transform = inRijn.CreateEncryptor(inPassword, initVectorBytes);
		byte[] bytes = Encoding.UTF8.GetBytes(encryptingText);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		byte[] inArray = memoryStream.ToArray();
		memoryStream.Close();
		cryptoStream.Close();
		return Convert.ToBase64String(inArray);
	}

	public static string Decrypt(string cipherText, RijndaelManaged inRijn, ref byte[] inPassword)
	{
		string text = "";
		try
		{
			ICryptoTransform transform = inRijn.CreateDecryptor(inPassword, initVectorBytes);
			byte[] array = Convert.FromBase64String(cipherText);
			MemoryStream memoryStream = new MemoryStream(array);
			CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
			byte[] array2 = new byte[array.Length];
			int count = cryptoStream.Read(array2, 0, array2.Length);
			memoryStream.Close();
			cryptoStream.Close();
			text = Encoding.UTF8.GetString(array2, 0, count);
			return text.Replace("\0", "");
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
