namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_LostRelic : MessageBase
{
	public string UIDOfAttacker;

	public string DisplayNameOfAttacker;

	public int RelicWaveTakenFrom;

	public byte RelicIndexTaken;

	public bool WasLostFromRace;
}
