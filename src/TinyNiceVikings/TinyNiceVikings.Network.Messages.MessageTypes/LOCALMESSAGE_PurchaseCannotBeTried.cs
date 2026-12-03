using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class LOCALMESSAGE_PurchaseCannotBeTried : MessageBase
{
	public string Heading;

	public LOCALMESSAGE_PurchaseCannotBeTried()
	{
		messagetype = NETWORKMESSAGETYPE.ServerPurchaseNotAvailable;
		Message_DisplayTextForUser = new List<string>();
		Message_DisplayTextForUser.Add("The Last Vikings purchasing server is temporarily unavailable.~~Please try again later. If this problem persists please contact us via the options screen.");
		Message_DisplayTextForUser.Add("We are very sorry for the inconvenience!");
		Heading = "SERVER UNAVAILABLE";
		Message_DisplayTextForUser = Message_DisplayTextForUser;
	}
}
