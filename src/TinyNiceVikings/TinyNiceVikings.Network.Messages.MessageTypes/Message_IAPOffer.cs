using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_IAPOffer
{
	private List<string> AppIDentifiers;

	private List<int> NewLootValues;

	private List<GiftPack> giftpack;
}
