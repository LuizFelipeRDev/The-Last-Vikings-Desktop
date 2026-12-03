using System.Collections.Generic;
using Spring.Comms;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_AddFriend : MessageBase
{
	public int HID;

	public string DName;

	public List<SocialType> st;

	public List<string> stuid;

	public byte Srce;

	public Message_AddFriend()
	{
		stuid = new List<string>();
		st = new List<SocialType>();
	}
}
