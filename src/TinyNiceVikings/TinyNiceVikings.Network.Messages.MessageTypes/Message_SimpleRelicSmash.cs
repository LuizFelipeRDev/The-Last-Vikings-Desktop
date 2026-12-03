namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_SimpleRelicSmash : MessageBase
{
	public string UIDOfAttacker;

	public string DisplayNameOfAttacker;

	public byte WasLostFromRace;

	public int CurrentPrimaryHeroIndex;

	public bool DidShowMercy;

	public Message_SimpleRelicSmash()
	{
		messagetype = NETWORKMESSAGETYPE.LostRelic;
	}
}
