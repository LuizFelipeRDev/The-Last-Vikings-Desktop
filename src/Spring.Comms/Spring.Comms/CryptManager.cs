namespace Spring.Comms;

public class CryptManager
{
	private static CryptManager CyManager;

	public static CryptManager Singleton
	{
		get
		{
			if (CyManager == null)
			{
				CyManager = new CryptManager();
			}
			return CyManager;
		}
	}

	private CryptManager()
	{
	}

	public string EncodeString(string inString)
	{
		return inString;
	}

	public string DecodeString(string instring)
	{
		return instring;
	}
}
