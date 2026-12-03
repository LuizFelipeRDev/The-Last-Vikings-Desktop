namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_PVPGameResult : MessageBase
{
	public string DisplayNameOfAttacker;

	public bool WasVictory;

	public int PVP_INVENTORYORDER_CastToInt;

	public int MainHeroID;

	public string NameOfAlly;

	public int NumberStolen;

	public bool WasNemesisLoss;

	public string UIDOfAttacker;

	public Message_PVPGameResult()
	{
		WasNemesisLoss = false;
	}
}
