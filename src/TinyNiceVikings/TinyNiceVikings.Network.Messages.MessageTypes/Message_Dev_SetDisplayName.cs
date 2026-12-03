using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_Dev_SetDisplayName : MessageBase
{
	public string NDNm;

	public string Heading;

	public Message_Dev_SetDisplayName(List<string> TextToShow, string _Heading, string DisplayName)
	{
		NDNm = DisplayName;
		Heading = _Heading;
		messagetype = NETWORKMESSAGETYPE.None;
		Message_DisplayTextForUser = TextToShow;
	}
}
