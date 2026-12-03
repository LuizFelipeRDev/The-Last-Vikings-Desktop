using System;
using System.Security.Cryptography;
using System.Text;

namespace Spring.Comms.Utils;

public class AssymHelper
{
	public static byte[] EncryptHashKeyWithAssym(string asymMod, string asymExpo, string CSPK)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		RSAParameters parameters = new RSAParameters
		{
			Modulus = Convert.FromBase64String(asymMod)
		};
		if (parameters.Modulus.Length == 65)
		{
			byte[] array = new byte[64];
			Array.Copy(parameters.Modulus, 1, array, 0, 64);
			parameters.Modulus = array;
		}
		parameters.Exponent = Convert.FromBase64String(asymExpo);
		rSACryptoServiceProvider.ImportParameters(parameters);
		byte[] bytes = Encoding.UTF8.GetBytes(CSPK);
		byte[] array2 = rSACryptoServiceProvider.Encrypt(bytes, fOAEP: true);
		CSPK = Convert.ToBase64String(array2);
		return array2;
	}

	public static string EncryptHashKeyWithAssymWithString(string asymMod, string asymExpo, string CSPK)
	{
		CSPK = Convert.ToBase64String(EncryptHashKeyWithAssym(asymMod, asymExpo, CSPK));
		return CSPK;
	}
}
