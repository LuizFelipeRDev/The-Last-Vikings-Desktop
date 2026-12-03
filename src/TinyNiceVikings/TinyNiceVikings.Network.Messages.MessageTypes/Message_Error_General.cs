using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_Error_General : MessageBase
{
	public string Heading;

	public string ErrorSTring;

	public Message_Error_General(List<string> TextToShow, string _Heading, string _ErrorSTring)
	{
		ErrorSTring = _ErrorSTring;
		Heading = _Heading;
		messagetype = NETWORKMESSAGETYPE.GeneralNotification;
		Message_DisplayTextForUser = TextToShow;
	}
}
