using SEngine;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_SmashReply : MessageBase
{
	public string DisplayNameOfAttacker;

	public int CurrentPrimaryHeroIndex;

	public Vector2Int TypeOfGiftc;

	public string Csu;
}
