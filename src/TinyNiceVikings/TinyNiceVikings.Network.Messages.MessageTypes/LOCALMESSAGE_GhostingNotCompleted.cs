using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class LOCALMESSAGE_GhostingNotCompleted : MessageBase
{
	public LOCALMESSAGE_GhostingNotCompleted()
	{
		Message_DisplayTextForUser = new List<string>();
		string item = "THERE IS AN ISSUE, YOU HAVE BEEN ASSIGNED A NEW USER ID DUE TO AN ACCOUNT CONFLICT";
		Message_DisplayTextForUser.Add(item);
		item = "THIS IS PROBABLY DUE TO PLAYING WTH THE SAME ACCOUNT ON MORE THAN ONE DEVICE.";
		Message_DisplayTextForUser.Add(item);
		item = "DON'T WORRY! WE NORMALLY RESOLVE THIS WITHOUT YOU EVER NOTICING, BUT IN THIS CASE WE CAN'T COMPLETE THE ACTION THROUGH OUR SERVER.~~";
		Message_DisplayTextForUser.Add(item);
		item = "PLEASE FULLY EXIT THE APP AND TRY AGAIN IN A FEW MINUTES...";
		Message_DisplayTextForUser.Add(item);
	}
}
