using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SEngine;
using Spring.Comms;
using Spring.Comms.Errors;
using Spring.Comms.Interface;
using Spring.Comms.Request;
using Spring.Comms.Utils;

namespace TinyNiceVikings.Network;

internal class LogInManager : SpringTCPSocketInterface
{
	public enum Servers
	{
		LIVE,
		TEST,
		LOCAL
	}

	private bool Connecting = false;

	private string ServerIP;

	private int ServerPort;

	private string LastVikingUserID;

	private string FacebookID;

	public string PixonaID = "";

	public string AccessToken = "";

	public bool HasAccessToken = false;

	private Player Player;

	private const string LIVE_SERVER_IP = "server.thelastvikingsgame.com";

	private const string TEST_SERVER_IP = "testserver.thelastvikingsgame.com";

	private const string LOCAL_SERVER_IP = "192.168.1.164";

	public LogInManager(Player player)
	{
		Player = player;
		byte[] inPassword = null;
		string encryptingText = "{\"V\":\"v1\",\"PK\":\"91780f03-0956-40ce-a976-d7c3a24cb4a9\",\"EReq\":\"Session\",\"EData\":\"10\"}";
		RijndaelManaged rijndaelManaged = StringCipher.GetRijndaelManaged("kas2984fdskj32981", ref inPassword);
		string s = StringCipher.Encrypt(encryptingText, rijndaelManaged, ref inPassword);
		byte[] bytes = Convert.FromBase64String(s);
		string text = Encoding.ASCII.GetString(bytes);
		switch (FlagSettings.server)
		{
		case Servers.LIVE:
			ServerIP = "server.thelastvikingsgame.com";
			break;
		case Servers.TEST:
			ServerIP = "testserver.thelastvikingsgame.com";
			break;
		case Servers.LOCAL:
			ServerIP = "192.168.1.164";
			break;
		}
		ServerPort = 11000;
		SpringCommManager.Singleton.AddClientSpringComTCPSocketInterface(this);
		LastVikingUserID = player.socialData.GetThisUID(SocialType.Vikings_UID, out var HasThisID);
		FacebookID = player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
		PixonaID = player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
		AccessToken = player.socialData.AccessToken;
		TryConnect();
	}

	public void Response(Player player, string PixonaID)
	{
		player.socialData.NeedsToRegisterWithServer = true;
		player.SaveThisPlayer();
	}

	private void TryConnect()
	{
		if (Connecting)
		{
			return;
		}
		Connecting = true;
		Task task = new Task(delegate
		{
			SpringCommManager.Singleton.Initialize();
			Thread.Sleep(2000);
			bool flag;
			do
			{
				Thread.Sleep(1000);
				flag = SpringCommManager.Singleton.StartConnection(ServerIP, ServerPort);
				Connecting = false;
			}
			while (!flag);
		});
		task.Start();
	}

	private void TryVikingLogin()
	{
		Task task = new Task(delegate
		{
			do
			{
				Thread.Sleep(1000);
			}
			while (!SpringCommManager.Singleton.IsSessionConnected);
			AccessToken = Player.socialData.AccessToken;
			string accessToken = AccessToken;
			bool HasThisID = false;
			LastVikingUserID = Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			string inGameAccID = SocialTypes.PrependReturn(SocialType.Vikings_UID, LastVikingUserID);
			SpringCommManager.Singleton.LoginWithGameAccount(accessToken, inGameAccID, SocialType.Vikings_UID);
		});
		task.Start();
	}

	void SpringTCPSocketInterface.Disconnected()
	{
		Logger.Log("SAM::", "DISCONNECTED");
		TryConnect();
	}

	void SpringTCPSocketInterface.Connected()
	{
		Logger.Log("SAM::", "CONNECTED");
		SpringCommManager.Singleton.StartSession();
	}

	void SpringTCPSocketInterface.FailedConnection()
	{
		Logger.Log("SAM::", "CONNECT FAILED");
		TryConnect();
	}

	void SpringTCPSocketInterface.SessionConnected()
	{
		Logger.Log("SAM::", "SESSIONCONNECTED");
		TryVikingLogin();
	}

	void SpringTCPSocketInterface.SessionDisconnected()
	{
		Logger.Log("SAM::", "SESSIONDISCONNECTED");
	}

	void SpringTCPSocketInterface.LoginSucceded(LoginResponse inResponse)
	{
		Logger.Log("SAM::", "LOGINCONNECTED");
		if (AccessToken == "" || AccessToken == "null" || AccessToken == "NULL" || AccessToken == null)
		{
			AccessToken = inResponse.ATOK;
			HasAccessToken = true;
		}
	}

	void SpringTCPSocketInterface.LoginFailed(ErrorDataPacket inEDP)
	{
		if (inEDP.MsgHeadStacks[0] == CommsError.NO_CONNECTION || inEDP.MsgHeadStacks[0] == CommsError.TIMEOUT)
		{
			Logger.Log("SAM::", "RE_LOGIN FROM FAIL");
			TryVikingLogin();
		}
		else if (inEDP.MsgHeadStacks[0] == LoginError.FACEBOOK_NO_SUB_ACCOUNT)
		{
			TryVikingLogin();
		}
		Logger.Log("SAM::", "LOGINFAILED");
	}
}
