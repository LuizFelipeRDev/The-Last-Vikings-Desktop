using System.Collections.Generic;
using Newtonsoft.Json;
using Spring.Comms;
using Spring.Comms.Request;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Message_Manager;
using TinyNiceVikings.Network.Messages;

namespace TinyNiceVikings.Server;

internal class DoSendMessage
{
	private MessageManager.DEL_ServerRespondedToSendMessage delegateCallback;

	private Player Player;

	private string MsgID;

	private SendableMessage MsgToSend;

	private SendMessageRequest ClientRequest;

	public DoSendMessage(SendMessageRequest inRequest, MessageManager.DEL_ServerRespondedToSendMessage inDelegate, Player inPlayer, SendableMessage sendableMsg)
	{
		MsgID = sendableMsg.UID;
		delegateCallback = inDelegate;
		Player = inPlayer;
		MsgToSend = sendableMsg;
		DoRequest(inRequest);
	}

	public void DoRequest(SendMessageRequest inRequest)
	{
		ClientRequest = inRequest;
		List<string> list = new List<string>();
		list.Add(SocialTypes.PrependReturn(SocialType.Vikings_UID, MsgToSend.VikingsIDToSendMessageTo));
		bool HasThisID;
		string sID = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
		if (!HasThisID)
		{
			SendMessageResponse sendmessageresponse = new SendMessageResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(Player, sendmessageresponse, MsgID);
			return;
		}
		PixPackage pixPackage = new PixPackage
		{
			PPID = MsgID,
			SID = sID
		};
		string pLOH = MsgToSend.messagebase.GetType().Name.ToString();
		string pLO = JsonConvert.SerializeObject(MsgToSend.messagebase);
		pixPackage.PLOH = pLOH;
		pixPackage.PLO = pLO;
		pixPackage.PT = "LVK_MSG";
		if (!SpringCommManager.Singleton.SendServerProcessedPackage(list, pixPackage, CallToDelegate))
		{
			SendMessageResponse sendmessageresponse2 = new SendMessageResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(Player, sendmessageresponse2, MsgID);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is SendPixBoxPackageResponse sendPixBoxPackageResponse))
		{
			SendMessageResponse sendmessageresponse = new SendMessageResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(Player, sendmessageresponse, MsgID);
			return;
		}
		bool flag = false;
		if (sendPixBoxPackageResponse.REFAIL != null)
		{
			flag = sendPixBoxPackageResponse.REFAIL.Count > 0;
			for (int i = 0; i < sendPixBoxPackageResponse.REFAIL.Count; i++)
			{
				sendPixBoxPackageResponse.REFAIL[i] = SocialTypes.StripPrepend(sendPixBoxPackageResponse.REFAIL[i]);
			}
		}
		if (flag)
		{
			SendMessageResponse sendmessageresponse2 = new SendMessageResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(Player, sendmessageresponse2, MsgID);
		}
		else
		{
			SendMessageResponse sendmessageresponse3 = new SendMessageResponse(ServerRequestErrorType.NoError_EverythingIsGreat);
			delegateCallback(Player, sendmessageresponse3, MsgID);
		}
	}
}
