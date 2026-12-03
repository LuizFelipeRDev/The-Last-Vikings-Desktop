using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class MessageBase_GeneralAnnouncement : MessageBase
{
	public string Heading;

	public MessageBase_GeneralAnnouncement(List<string> TextToShow, string _Heading)
	{
		Heading = _Heading;
		messagetype = NETWORKMESSAGETYPE.GeneralNotification;
		Message_DisplayTextForUser = TextToShow;
	}
}
