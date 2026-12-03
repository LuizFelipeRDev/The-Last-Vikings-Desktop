using System;
using Spring.Comms;
using Spring.Comms.Core.PushProcessors;
using Spring.Comms.Interface;
using Spring.Comms.Request;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.Social;
using TinyNiceVikings.Server;

namespace TinyNiceVikings.Network.Message_Manager;

internal class MessageManager : SpringTCPSocketInterface
{
	public delegate void DEL_ServerRespondedToMessageRequest(MessageResponse messageresponse, Player player);

	public delegate void DEL_ServerRespondedToSendMessage(Player player, SendMessageResponse sendmessageresponse, string UIDOfMessage);

	internal static int MinutesBetweenPollingInbox = 2;

	private DateTime TimeLastRequested;

	private DateTime TimeLastServerStatusRequested;

	private LogInManager loginmanager;

	private Player RefOf_Player_MustBeReplacedOnLoadOrCloudLoad;

	private bool IsCurrentlySendingMessage_Or_Polling;

	private bool HasLoggedIn;

	private bool HasGotFirstStatusFromServer;

	private bool sent = false;

	public MessageManager(Player player)
	{
		PushGetInbox_Processor inBasePushProcessor = new PushGetInbox_Processor(ServerRespondedToMessageRequest, player);
		PushProcessorManager.Singleton.RegisterPushProcessor<PushGetInbox_Processor>(inBasePushProcessor);
		HasLoggedIn = false;
		IsCurrentlySendingMessage_Or_Polling = false;
		SpringCommManager.Singleton.AddClientSpringComTCPSocketInterface(this);
		bool WasServerTime = false;
		TimeLastRequested = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		RefOf_Player_MustBeReplacedOnLoadOrCloudLoad = player;
		loginmanager = new LogInManager(player);
	}

	private void DoServerStatusRequest(Player player)
	{
		IsCurrentlySendingMessage_Or_Polling = true;
		bool WasServerTime = false;
		TimeLastServerStatusRequested = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		Social_ID_Pair bestSocialID = player.socialData.GetBestSocialID();
		GetGameStateFromServerRequest getserverstatusrequest = new GetGameStateFromServerRequest(bestSocialID.socialsignintype, bestSocialID.Social_UID);
		DoGetServerVersion doGetServerVersion = new DoGetServerVersion(getserverstatusrequest, ServerRespondedToMessageRequest, player);
	}

	public void UpdateMessageManager(Player player)
	{
		if (loginmanager.HasAccessToken)
		{
			player.socialData.AccessToken = loginmanager.AccessToken;
			loginmanager.HasAccessToken = false;
			player.SaveThisPlayer();
		}
		if (!SpringCommManager.Singleton.IsSessionConnected || IsCurrentlySendingMessage_Or_Polling)
		{
			return;
		}
		if (HasLoggedIn && !HasGotFirstStatusFromServer)
		{
			DoServerStatusRequest(player);
			return;
		}
		if (player.playermessagemanager.messagesToSend.Count > 0)
		{
			for (int i = 0; i < player.playermessagemanager.messagesToSend.Count; i++)
			{
				if (!player.playermessagemanager.messagesToSend[i].IsSending)
				{
					SendMessageToOtherUser(player.playermessagemanager.messagesToSend[i], player);
					break;
				}
			}
		}
		DateTime dateTime = TimeLastRequested.AddMinutes(MinutesBetweenPollingInbox);
		bool WasServerTime;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		if (dateTimeNow > dateTime && !IsCurrentlySendingMessage_Or_Polling)
		{
			IsCurrentlySendingMessage_Or_Polling = true;
			bool HasThisID = false;
			string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			TimeLastRequested = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			PollInboxRequest inRequest = new PollInboxRequest(thisUID);
			DoGetInbox doGetInbox = new DoGetInbox(inRequest, ServerRespondedToMessageRequest, player);
		}
	}

	private void MakeNewRequest(Player player)
	{
		Social_ID_Pair bestSocialID = player.socialData.GetBestSocialID();
		MessageRequest messagerequest = new MessageRequest(Game1.VersionNumber, bestSocialID.Social_UID, bestSocialID.socialsignintype);
		SERVERREQUESTFORMESSAGE(messagerequest, player, ServerRespondedToMessageRequest);
	}

	private void SERVERREQUESTFORMESSAGE(MessageRequest messagerequest, Player player, DEL_ServerRespondedToMessageRequest outdelegate)
	{
	}

	public void ServerRespondedToMessageRequest(MessageResponse messageresponse, Player player)
	{
		if (messageresponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			for (int i = 0; i < messageresponse.messages.Count; i++)
			{
				if (messageresponse.messages[i] is Message_Serverstatus)
				{
					HasGotFirstStatusFromServer = true;
				}
				PendingMessages.AddNewmessage(messageresponse.messages[i], player);
			}
		}
		IsCurrentlySendingMessage_Or_Polling = false;
	}

	private void EGGONE_POLLINBOX()
	{
		PollINboxResponse pollINboxResponse = new PollINboxResponse(ServerRequestErrorType.PollInbox_NoNewMessages, null);
	}

	public void ServerRespondedToPollInbox(PollINboxResponse repsonse, Player player)
	{
		if (repsonse.error == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			for (int i = 0; i < repsonse.messages.Count; i++)
			{
				if (player.boatdatamanager.playerboatdata[0].SeatsBuilt >= 2 || !(repsonse.messages[0] is Message_PVPGameResult))
				{
					PendingMessages.AddNewmessage(repsonse.messages[i], player);
				}
			}
		}
		IsCurrentlySendingMessage_Or_Polling = false;
	}

	private void SendMessageToOtherUser(SendableMessage messagetosend, Player player)
	{
		IsCurrentlySendingMessage_Or_Polling = true;
		messagetosend.TimeSent = Game1.timemanager.GetDateTimeNow(out var _);
		messagetosend.IsSending = true;
		SendMessageRequest inRequest = new SendMessageRequest(messagetosend.VikingsIDToSendMessageTo);
		DoSendMessage doSendMessage = new DoSendMessage(inRequest, ServerRespondedToSendMessageToOtherUser, player, messagetosend);
	}

	public void ServerRespondedToSendMessageToOtherUser(Player player, SendMessageResponse sendmessageresponse, string UIDOfMessage)
	{
		if (sendmessageresponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			bool flag = false;
			for (int num = player.playermessagemanager.messagesToSend.Count - 1; num > -1; num--)
			{
				if (player.playermessagemanager.messagesToSend[num].UID == UIDOfMessage)
				{
					player.playermessagemanager.messagesToSend.RemoveAt(num);
					flag = true;
					break;
				}
			}
		}
		else
		{
			for (int num2 = player.playermessagemanager.messagesToSend.Count - 1; num2 > -1; num2--)
			{
				player.playermessagemanager.messagesToSend[num2].IsSending = false;
			}
		}
		IsCurrentlySendingMessage_Or_Polling = false;
	}

	public void EGG_MOVE_SendMessageDrectlyToAnotherPlayer(SendMessageRequest messagerequest, DEL_ServerRespondedToSendMessage outdelegate, Player player, string UIDOFMessage)
	{
		SendMessageResponse sendmessageresponse = new SendMessageResponse(ServerRequestErrorType.NoError_EverythingIsGreat);
		outdelegate(player, sendmessageresponse, UIDOFMessage);
	}

	void SpringTCPSocketInterface.Connected()
	{
	}

	void SpringTCPSocketInterface.Disconnected()
	{
	}

	void SpringTCPSocketInterface.FailedConnection()
	{
	}

	void SpringTCPSocketInterface.SessionConnected()
	{
	}

	void SpringTCPSocketInterface.SessionDisconnected()
	{
	}

	void SpringTCPSocketInterface.LoginSucceded(LoginResponse inResponse)
	{
		HasLoggedIn = true;
	}

	void SpringTCPSocketInterface.LoginFailed(ErrorDataPacket inErrorDataPacket)
	{
	}
}
