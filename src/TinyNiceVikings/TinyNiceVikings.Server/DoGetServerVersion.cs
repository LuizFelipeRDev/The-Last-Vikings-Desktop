using System.Collections.Generic;
using Spring.Comms;
using Spring.Comms.Request;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Message_Manager;
using TinyNiceVikings.Network.Messages;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.Server;

internal class DoGetServerVersion
{
	private static string GameCode = "LVK";

	private MessageManager.DEL_ServerRespondedToMessageRequest delegateCallback;

	private Player Player;

	public DoGetServerVersion(GetGameStateFromServerRequest getserverstatusrequest, MessageManager.DEL_ServerRespondedToMessageRequest inDelegate, Player inPlayer)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		DoRequest(getserverstatusrequest);
	}

	public void DoRequest(GetGameStateFromServerRequest getserverstatusrequest)
	{
		string inRegionVersion = "SIN";
		if (!SpringCommManager.Singleton.GetGameRegionVersion(GameCode, inRegionVersion, CallToDelegate))
		{
			List<MessageBase> list = new List<MessageBase>();
			Message_Serverstatus item = new Message_Serverstatus();
			MessageResponse messageresponse = new MessageResponse(list, ServerRequestErrorType.NoInternet);
			list.Add(item);
			delegateCallback(messageresponse, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		Get_GameRegionVersionResponse get_GameRegionVersionResponse = inResponse as Get_GameRegionVersionResponse;
		List<MessageBase> list = new List<MessageBase>();
		Message_Serverstatus message_Serverstatus = new Message_Serverstatus();
		MessageResponse messageresponse = new MessageResponse(list, ServerRequestErrorType.NoError_EverythingIsGreat);
		if (get_GameRegionVersionResponse == null)
		{
			message_Serverstatus.VersionNumberForThisUsersRegionAndPlatform = 0;
		}
		else
		{
			message_Serverstatus.VersionNumberForThisUsersRegionAndPlatform = int.Parse(get_GameRegionVersionResponse.V);
		}
		list.Add(message_Serverstatus);
		delegateCallback(messageresponse, Player);
	}
}
