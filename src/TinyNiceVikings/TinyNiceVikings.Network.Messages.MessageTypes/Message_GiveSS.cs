using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_GiveSS : MessageBase
{
	public int SS;

	public Message_GiveSS(int SouStnes, List<string> _Message_DisplayTextForUser)
	{
		Message_DisplayTextForUser = _Message_DisplayTextForUser;
		SS = SouStnes * 3;
	}
}
