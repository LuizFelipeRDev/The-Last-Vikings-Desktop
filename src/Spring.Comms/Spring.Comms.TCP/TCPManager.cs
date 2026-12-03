using System.Security.Cryptography;
using Spring.Comms.Utils;

namespace Spring.Comms.TCP;

internal class TCPManager
{
	private TCPMainLoop mMainLoop;

	private RijndaelManaged TCPRijn;

	private SpringCommManager SpringCommManager;

	private byte[] TCPRijnKey;

	private static volatile string TCPHASHKEY = "kas2984fdskj32981";

	private int CurrentIndex;

	public TCPManager(SpringCommManager inSpringCommManager)
	{
		SpringCommManager = inSpringCommManager;
		TCPRijn = StringCipher.GetRijndaelManaged(TCPHASHKEY, ref TCPRijnKey);
		mMainLoop = new TCPMainLoop(SpringCommManager);
	}

	public bool StartConnection(string inIP, int inPort)
	{
		return mMainLoop.InitMainLoop(inIP, inPort);
	}

	public void ForceDisconnect()
	{
		mMainLoop.Disconnect();
	}

	public int GetPacketIndex()
	{
		return CurrentIndex++;
	}

	public TCPRequest GetRequest()
	{
		TCPRequest tCPRequest = new TCPRequest(mMainLoop, GetPacketIndex());
		tCPRequest.TCPRijn = TCPRijn;
		tCPRequest.TCPRijnKey = TCPRijnKey;
		return tCPRequest;
	}
}
