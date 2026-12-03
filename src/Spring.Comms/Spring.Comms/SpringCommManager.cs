using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using Spring.Comms.Core;
using Spring.Comms.Core.GameEvents;
using Spring.Comms.Core.PushProcessors;
using Spring.Comms.Core.Region;
using Spring.Comms.Interface;
using Spring.Comms.Request;
using Spring.Comms.Response;
using Spring.Comms.Utils;

namespace Spring.Comms;

public class SpringCommManager : SpringTCPSocketInterface
{
	public static string MSGIDEVENTSTART = "!";

	private static SpringCommManager mSpringCommManager;

	internal string mSessionID;

	internal string mPixonaAToken;

	internal string mPixonaID;

	internal int mNumberOfRunningRequest;

	internal bool mSessionConnected;

	internal bool mLoginSucceded;

	internal bool mConnected;

	internal int mPixBoxCheckTime = 2000;

	internal SocialType mLoginType = SocialType.None;

	internal Dictionary<SocialType, string> mSocialToID = new Dictionary<SocialType, string>();

	internal Dictionary<SocialType, string> mSocialToATOKEN = new Dictionary<SocialType, string>();

	internal TCPSocketInterfaceManager TCPSocketInterManager;

	internal PushProcessorManager PushProcessManager;

	internal RequestPumpManager PumpMgr;

	internal RequestManager CRM;

	internal RijndaelManaged GeneralRijin;

	internal byte[] GeneralRijinHashKey;

	internal RijndaelManaged UserRijin;

	internal byte[] UserRijinHashKey;

	internal volatile string GeneralUserHashKey = "kas2984fdskj32981";

	internal volatile string GeneralCommunicationKey = "7juifjcuek";

	internal volatile string UserCommunicationHashKey = "kas2984fdskj32981";

	internal volatile string UserCommunicationKey = "7juifjcuek";

	internal volatile string CommunicationHashKey = "";

	internal volatile string USessMod = "";

	internal volatile string USessPubKey = "";

	public static SpringCommManager Singleton
	{
		get
		{
			if (mSpringCommManager == null)
			{
				mSpringCommManager = new SpringCommManager();
			}
			return mSpringCommManager;
		}
	}

	public bool IsSessionConnected => mSessionConnected;

	public bool ConnectedToServer
	{
		get
		{
			if (mPixonaAToken != "" && mLoginSucceded)
			{
				return mSessionConnected;
			}
			return false;
		}
	}

	internal RequestPumpManager PumpMGR()
	{
		return PumpMgr;
	}

	public string GetUserPixonaID()
	{
		return mPixonaID;
	}

	public SpringCommManager()
	{
		TCPSocketInterManager = new TCPSocketInterfaceManager();
		PushProcessManager = new PushProcessorManager();
		TCPSocketInterManager.AddInterface(this);
		GeneralRijin = StringCipher.GetRijndaelManaged(GeneralUserHashKey, ref GeneralRijinHashKey);
	}

	public void Initialize()
	{
		if (CRM == null && PumpMgr == null)
		{
			CRM = new RequestManager(this);
			PumpMgr = new RequestPumpManager();
		}
	}

	public void PumpAndDump()
	{
		if (CRM != null && PumpMgr != null)
		{
			PumpMgr.ProcessPump();
			PushProcessManager.ProcessPump();
		}
	}

	public bool StartConnection(string inIP, int inPort)
	{
		if (CRM == null || PumpMgr == null)
		{
			return false;
		}
		return CRM.StartConnection(inIP, inPort);
	}

	public bool ForceDisconnect()
	{
		if (CRM == null || PumpMgr == null)
		{
			return false;
		}
		CRM.ForceDisconnect();
		return true;
	}

	public void AddClientSpringComTCPSocketInterface(SpringTCPSocketInterface inInterface)
	{
		TCPSocketInterManager.AddInterface(inInterface);
	}

	public void StartSession(string inSessionID = "")
	{
		SessionResponseHandler sessionResponseHandler = new SessionResponseHandler(this);
		Session session = new Session
		{
			SCOMMKEY = mSessionID
		};
		if (inSessionID == "")
		{
			mSessionID = session.GenerateSessionUID();
		}
		else
		{
			mSessionID = inSessionID;
		}
		sessionResponseHandler.SCOMMKEY = mSessionID;
		session.SCOMMKEY = mSessionID;
		CRM.SendRequest(session, sessionResponseHandler);
	}

	public void ReconnectSession()
	{
		SessionResponseHandler sessionResponseHandler = new SessionResponseHandler(this);
		sessionResponseHandler.SCOMMKEY = mSessionID;
		CRM.SendRequest(new Session
		{
			SCOMMKEY = mSessionID
		}, sessionResponseHandler);
	}

	public void Login()
	{
		if (mSessionConnected)
		{
			string regionString = RegionHelper.GetRegionString();
			LoginResponseHandler inHandler = new LoginResponseHandler(this);
			Login inReq = new Login
			{
				PIXID = "",
				ATokenID = "",
				SubAcc = true,
				REG = regionString
			};
			CRM.SendRequest(inReq, inHandler);
		}
	}

	public void LoginWithGameAccount(string inGAToken, string inGameAccID, SocialType inType)
	{
		if (mSessionConnected)
		{
			string regionString = RegionHelper.GetRegionString();
			LoginResponseHandler inHandler = new LoginResponseHandler(this);
			Login inReq = new Login
			{
				ATokenID = inGAToken,
				SubAcc = true,
				SubAccID = inGameAccID,
				REG = regionString,
				PIXID = "",
				SType = inType
			};
			CRM.SendRequest(inReq, inHandler);
			mPixonaAToken = inGAToken;
		}
	}

	public bool LoginWithSubAccount(string inAToken, SocialType inType, RequestProcessed inRequestProcessed, string inPixonaID = "", string inSubAccID = "")
	{
		if (!mSessionConnected)
		{
			return false;
		}
		string regionString = RegionHelper.GetRegionString();
		Sub_Login inReq = new Sub_Login
		{
			PIXID = inPixonaID,
			ATokenID = inAToken,
			SubAcc = true,
			SubAccID = inSubAccID,
			REG = regionString,
			SType = inType
		};
		CRM.SendRequest<Sub_LoginResponse>(inReq, inRequestProcessed);
		mPixonaAToken = inAToken;
		return true;
	}

	public bool DoRequest<Res>(DataPacket inReq, RequestProcessed inRequestProcessed, bool inPump = true)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		CRM.SendRequest<Res>(inReq, inRequestProcessed, inPump);
		return true;
	}

	public bool DoGoogleIAPValidation(IAP_GoogleCheck inGCheck, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		CRM.SendRequest<IAP_GoogleCheckResponse>(inGCheck, inRequestProcessed);
		return true;
	}

	public bool DoAmazonIAPValidation(IAP_AmazonCheck inACheck, RequestProcessed inRequestProcessed)
	{
		throw new Exception("symbols were placed wrongly, christine shifted them into the function so the function still exists and it builds for everyone on other platforms, but it should not call this on other platforms, jeff check this if you see this");
	}

	public bool DoIOSIAPValidation(IAP_IOSCheck inIOSCheck, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		CRM.SendRequest<IAP_IOSCheckResponse>(inIOSCheck, inRequestProcessed);
		return true;
	}

	public bool GetGameRegionVersion(string inGameCode, string inRegionVersion, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		Get_GameRegionVersion get_GameRegionVersion = new Get_GameRegionVersion();
		get_GameRegionVersion.GC = inGameCode;
		get_GameRegionVersion.RC = inRegionVersion;
		CRM.SendRequest<Get_GameRegionVersionResponse>(get_GameRegionVersion, inRequestProcessed);
		return true;
	}

	public bool GetPixID(string inToken, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		GetPixID inReq = new GetPixID
		{
			PID = mPixonaID,
			ATokenID = inToken
		};
		CRM.SendRequest<GetPixIDResponse>(inReq, inRequestProcessed);
		return true;
	}

	public bool GetTimeFromServer(RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		GetDateFromServer inReq = new GetDateFromServer();
		CRM.SendRequest<GetDateFromServer_Response>(inReq, inRequestProcessed);
		return true;
	}

	[Obsolete("Method from old version of Spring.Comms, added for TLV")]
	public bool ConfirmPackage(List<PixPackage> inPMsg)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		ConfirmPixBoxInboxResponseHandler inHandler = new ConfirmPixBoxInboxResponseHandler();
		ConfirmPixBoxInbox inReq = new ConfirmPixBoxInbox
		{
			PID = mPixonaID,
			MSGRec = inPMsg
		};
		CRM.SendRequest(inReq, inHandler);
		return true;
	}

	[Obsolete("Method from old version of Spring.Comms, added for TLV")]
	public void CheckInbox()
	{
		if (!(mPixonaAToken == "") && mLoginSucceded && mSessionConnected)
		{
			CheckPixBoxInboxResponseHandler inHandler = new CheckPixBoxInboxResponseHandler();
			CheckPixBoxInbox inReq = new CheckPixBoxInbox
			{
				PID = mPixonaID
			};
			CRM.SendRequest(inReq, inHandler);
		}
	}

	[Obsolete("Method from old version of Spring.Comms, added for TLV")]
	public bool SendServerProcessedPackage(List<string> inRecipients, PixPackage inMSG, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		PixPackage pixPackage = new PixPackage();
		SendPixBoxPackage inReq = new SendPixBoxPackage
		{
			PPCKG = inMSG,
			RECID = inRecipients
		};
		CRM.SendRequest<SendPixBoxPackageResponse>(inReq, inRequestProcessed);
		return true;
	}

	[Obsolete("Method from old version of Spring.Comms, added for TLV")]
	internal void ConfirmOutbox(List<PixPackage> inPMsg)
	{
		ConfirmPixBoxOutboxResponseHandler inHandler = new ConfirmPixBoxOutboxResponseHandler();
		ConfirmPixBoxOutbox inReq = new ConfirmPixBoxOutbox
		{
			PID = mPixonaID,
			MSGRec = inPMsg
		};
		CRM.SendRequest(inReq, inHandler);
	}

	[Obsolete("Method from old version of Spring.Comms, added for TLV")]
	internal void CheckOutbox()
	{
		if (!(mPixonaAToken == "") && mLoginSucceded && mSessionConnected)
		{
			CheckPixBoxOutboxResponseHandler inHandler = new CheckPixBoxOutboxResponseHandler();
			CheckPixBoxOutbox inReq = new CheckPixBoxOutbox
			{
				PID = mPixonaID
			};
			CRM.SendRequest(inReq, inHandler);
		}
	}

	public bool GetEventsLeaderboard(EVENTLEADERBOARDTYPE leaderboardType, string userId, int numberOfEntries, int start, List<string> idsToGet, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		return true;
	}

	public bool GetEventsMetadata(string eventId, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		Get_GameEventGetEventMetaFromEventID get_GameEventGetEventMetaFromEventID = new Get_GameEventGetEventMetaFromEventID();
		get_GameEventGetEventMetaFromEventID.ID = eventId;
		CRM.SendRequest<Get_GameEventGetEventMetaFromEventID_Response>(get_GameEventGetEventMetaFromEventID, inRequestProcessed);
		return true;
	}

	public bool SubmitGameEventRequest(string eventId, int score, string userId, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		Set_GameEventSubmitEventRequest set_GameEventSubmitEventRequest = new Set_GameEventSubmitEventRequest();
		set_GameEventSubmitEventRequest.EID = eventId;
		set_GameEventSubmitEventRequest.SCORE = score;
		set_GameEventSubmitEventRequest.ID = userId;
		CRM.SendRequest<Set_GameEventSubmitEventRequest_Response>(set_GameEventSubmitEventRequest, inRequestProcessed);
		return true;
	}

	public bool CollectReward(string eventId, string userId, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		Set_GameEventCollectReward set_GameEventCollectReward = new Set_GameEventCollectReward();
		set_GameEventCollectReward.EID = eventId;
		set_GameEventCollectReward.ID = userId;
		CRM.SendRequest<Set_GameEventCollectReward_Return>(set_GameEventCollectReward, inRequestProcessed);
		return true;
	}

	public bool ParticipateEventRequest(string eventId, string userId, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		Set_GameEventParticipationRequest set_GameEventParticipationRequest = new Set_GameEventParticipationRequest();
		set_GameEventParticipationRequest.EID = eventId;
		set_GameEventParticipationRequest.ID = userId;
		CRM.SendRequest<Set_GameEventParticipationRequest_Return>(set_GameEventParticipationRequest, inRequestProcessed);
		return true;
	}

	public bool GetEventsIDFromVersion(EventPlatforms platform, int currentVersion, RequestProcessed inRequestProcessed)
	{
		if (mPixonaAToken == "" || !mLoginSucceded || !mSessionConnected)
		{
			return false;
		}
		Get_GameEventGetAllEventsIDsFromVersion get_GameEventGetAllEventsIDsFromVersion = new Get_GameEventGetAllEventsIDsFromVersion();
		get_GameEventGetAllEventsIDsFromVersion.P = platform;
		get_GameEventGetAllEventsIDsFromVersion.PVER = currentVersion;
		CRM.SendRequest<GameEvents_GetGameEventIDsFromCurrentVersion_Response>(get_GameEventGetAllEventsIDsFromVersion, inRequestProcessed);
		return true;
	}

	void SpringTCPSocketInterface.SessionConnected()
	{
		mSessionConnected = true;
	}

	void SpringTCPSocketInterface.SessionDisconnected()
	{
		Thread.Sleep(1000);
		StartSession();
		mSessionConnected = false;
	}

	void SpringTCPSocketInterface.LoginSucceded(LoginResponse inResponse)
	{
		mLoginSucceded = true;
		mPixonaAToken = inResponse.ATOK;
	}

	void SpringTCPSocketInterface.LoginFailed(ErrorDataPacket inEDP)
	{
		mLoginType = SocialType.None;
		mPixonaAToken = "";
		mLoginSucceded = false;
	}

	void SpringTCPSocketInterface.Connected()
	{
		mConnected = true;
	}

	void SpringTCPSocketInterface.FailedConnection()
	{
		mConnected = false;
		mSessionConnected = false;
		mLoginSucceded = false;
		mPixonaAToken = "";
	}

	void SpringTCPSocketInterface.Disconnected()
	{
		mConnected = false;
		mSessionConnected = false;
		mLoginSucceded = false;
		mPixonaAToken = "";
	}
}
