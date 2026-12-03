using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class MessageBase_GiftThings : MessageBase
{
	public GiftPack giftpack;

	public string Heading;

	public int Avatar;

	public MessageBase_GiftThings(GiftPack _giftpack, List<string> TextToDraw, string _Heading, int _Avatar)
	{
		giftpack = _giftpack;
		Avatar = _Avatar;
		messagetype = NETWORKMESSAGETYPE.PrizeWin;
		Message_DisplayTextForUser = TextToDraw;
		Heading = _Heading;
	}
}
