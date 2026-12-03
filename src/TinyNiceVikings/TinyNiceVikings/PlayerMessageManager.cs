using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Network;

namespace TinyNiceVikings;

internal class PlayerMessageManager
{
	public List<SendableMessage> messagesToSend;

	public PlayerMessageManager()
	{
		messagesToSend = new List<SendableMessage>();
	}

	public void AddNewMessageToSend(MessageBase message, string UID_OfPersonToSendMessageTo, SocialType socialtype)
	{
		SendableMessage item = new SendableMessage(message, UID_OfPersonToSendMessageTo);
		messagesToSend.Add(item);
	}

	public void UpdatePlayerMessageManager()
	{
	}
}
