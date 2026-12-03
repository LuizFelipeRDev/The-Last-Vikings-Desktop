using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave : MessageBase
{
	public LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave()
	{
		Message_DisplayTextForUser = new List<string>();
		string item = "VERY VERY IMPORTANT MESSAGE! WE HAVE FOUND A CONFLICT IN YOUR ACCOUNT.";
		Message_DisplayTextForUser.Add(item);
		item = "THIS IS PROBABLY BECAUSE YOU HAVE ONE OR MORE GAMES IN PROGRESS ON DIFFERENT DEVICES, OR SIGNED IN TO ANOTHER SOCIAL ACCOUNT";
		Message_DisplayTextForUser.Add(item);
		item = "TO CONTINUE USING THIS GAME SAVE, PLEASE UPLOAD YOUR GAME TO THE CLOUD OTHERWISE YOU MAY LOSE YOUR SAVE DATA.~~IF THIS PROBLEM PERSISTS, PLEASE CONTACT US SUPPORT@SPRINGLOADEDSOFTWARE.COM";
		Message_DisplayTextForUser.Add(item);
		item = "IN SUMMARY, YOU SHOULD UPLOAD YOUR GAME TO THE CLOUD NOW! - OR EMAIL US.";
		Message_DisplayTextForUser.Add(item);
	}
}
