using System.Collections.Generic;
using Newtonsoft.Json;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Message_Manager;
using TinyNiceVikings.Network.Messages;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.Server;

internal class DoGetInbox
{
	private Player Player;

	private GetInbox RequestData;

	private MessageManager.DEL_ServerRespondedToMessageRequest delegateCallback;

	public DoGetInbox(PollInboxRequest inRequest, MessageManager.DEL_ServerRespondedToMessageRequest inDelegate, Player _player)
	{
		Player = _player;
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(PollInboxRequest inRequest)
	{
		bool HasThisID;
		string pID = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
		if (!HasThisID)
		{
			MessageResponse messageresponse = new MessageResponse(null, ServerRequestErrorType.NoInternet);
			delegateCallback(messageresponse, Player);
			return;
		}
		GetInbox inReq = (RequestData = new GetInbox
		{
			PID = pID
		});
		if (!SpringCommManager.Singleton.DoRequest<GetInboxResponse>(inReq, CallToDelegate))
		{
			MessageResponse messageresponse2 = new MessageResponse(null, ServerRequestErrorType.NoInternet);
			delegateCallback(messageresponse2, Player);
		}
	}

	public MessageBase GetMessageBase(PixPackage inPackage)
	{
		string pLOH = inPackage.PLOH;
		MessageBase result = null;
		switch (pLOH)
		{
		case "Message_AddFriend":
			result = JsonConvert.DeserializeObject<Message_AddFriend>(inPackage.PLO);
			break;
		case "Message_ChangePixonaID":
			result = JsonConvert.DeserializeObject<Message_ChangePixonaID>(inPackage.PLO);
			break;
		case "Message_ChangeVikingsIDr":
			result = JsonConvert.DeserializeObject<Message_ChangeVikingsIDr>(inPackage.PLO);
			break;
		case "Message_LostRelic":
			result = JsonConvert.DeserializeObject<Message_LostRelic>(inPackage.PLO);
			break;
		case "Message_NewVikingUID":
			result = JsonConvert.DeserializeObject<Message_NewVikingUID>(inPackage.PLO);
			break;
		case "Message_PVPGameResult":
			result = JsonConvert.DeserializeObject<Message_PVPGameResult>(inPackage.PLO);
			break;
		case "Message_Serverstatus":
			result = JsonConvert.DeserializeObject<Message_Serverstatus>(inPackage.PLO);
			break;
		case "Message_SimpleRelicSmash":
			result = JsonConvert.DeserializeObject<Message_SimpleRelicSmash>(inPackage.PLO);
			break;
		case "Messasge_SmashReply":
			result = JsonConvert.DeserializeObject<Message_SmashReply>(inPackage.PLO);
			break;
		case "MessageBase_GeneralAnnouncement":
			result = JsonConvert.DeserializeObject<MessageBase_GeneralAnnouncement>(inPackage.PLO);
			break;
		case "MessageBase_GiftThings":
			result = JsonConvert.DeserializeObject<MessageBase_GiftThings>(inPackage.PLO);
			break;
		case "Message_Dev_SetDisplayName":
			result = JsonConvert.DeserializeObject<Message_Dev_SetDisplayName>(inPackage.PLO);
			break;
		case "Message_GiveSS":
			result = JsonConvert.DeserializeObject<Message_Dev_SetDisplayName>(inPackage.PLO);
			break;
		}
		return result;
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetInboxResponse getInboxResponse))
		{
			MessageResponse messageresponse = new MessageResponse(null, ServerRequestErrorType.NoInternet);
			delegateCallback(messageresponse, Player);
			return;
		}
		List<MessageBase> list = new List<MessageBase>();
		if (getInboxResponse.PMSG != null)
		{
			foreach (PixPackage item in getInboxResponse.PMSG)
			{
				MessageBase messageBase = GetMessageBase(item);
				if (messageBase != null)
				{
					list.Add(messageBase);
				}
			}
		}
		MessageResponse messageresponse2 = new MessageResponse(list, ServerRequestErrorType.NoError_EverythingIsGreat);
		delegateCallback(messageresponse2, Player);
	}
}
