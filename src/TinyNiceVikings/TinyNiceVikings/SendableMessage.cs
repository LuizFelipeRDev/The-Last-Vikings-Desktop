using System;
using TinyNiceVikings.Network;

namespace TinyNiceVikings;

internal class SendableMessage
{
	public MessageBase messagebase;

	public string UID;

	public bool IsSending;

	public DateTime TimeSent;

	public string VikingsIDToSendMessageTo;

	public SendableMessage(MessageBase _message, string UIDToSendMessageTo)
	{
		messagebase = _message;
		UID = Guid.NewGuid().ToString();
		IsSending = false;
		VikingsIDToSendMessageTo = UIDToSendMessageTo;
	}
}
