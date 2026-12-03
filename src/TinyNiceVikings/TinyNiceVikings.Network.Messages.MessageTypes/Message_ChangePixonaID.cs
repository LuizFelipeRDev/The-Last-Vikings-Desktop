namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_ChangePixonaID : MessageBase
{
	public string SendersNewPixonaUID;

	public string SendersOldPixonaUID;

	public string SendersNewVikingsUID;

	public string SendersOldVikingsUID;
}
