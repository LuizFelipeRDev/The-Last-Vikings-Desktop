using System;
using System.Text;

namespace Spring.Comms.TCP;

public class TCPHelper
{
	public static readonly int MSGLENGTH = 4;

	public static readonly int PACKETIDLENGTH = 4;

	public static string CharacterTerminateString = "@!";

	public static byte[] CharacterTerminate = Encoding.ASCII.GetBytes(CharacterTerminateString);

	public static readonly int TERMINATELENGTH = CharacterTerminate.Length;

	public static string EncodeTo64(string toEncode)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(toEncode);
		return Convert.ToBase64String(bytes);
	}
}
