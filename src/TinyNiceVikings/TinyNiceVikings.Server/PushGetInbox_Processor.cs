using System.Collections.Generic;
using Newtonsoft.Json;
using Spring.Comms;
using Spring.Comms.Core.PushProcessors;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Message_Manager;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.Server;

internal class PushGetInbox_Processor : BasePushProcessor
{
	private Player Player;

	private GetInbox RequestData;

	private MessageManager.DEL_ServerRespondedToMessageRequest delegateCallback;

	public PushGetInbox_Processor(MessageManager.DEL_ServerRespondedToMessageRequest inDelegate, Player _player)
	{
		DataSerialzeType = typeof(PushInboxResponse);
		Player = _player;
		delegateCallback = inDelegate;
	}

	public MessageBase GetMessageBase(PixPackage inPackage)
	{
		string pLOH = inPackage.PLOH;
		MessageBase result = null;
		if (pLOH == "Message_LostRelic")
		{
			result = JsonConvert.DeserializeObject<Message_LostRelic>(inPackage.PLO);
		}
		else if (pLOH == "MessageBase_GiftThings")
		{
			result = JsonConvert.DeserializeObject<MessageBase_GiftThings>(inPackage.PLO);
		}
		return result;
	}

	public override void OnHandlePush(object inResponse)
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
