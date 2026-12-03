namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_Serverstatus : MessageBase
{
	public int VersionNumberForThisUsersRegionAndPlatform;

	public string CurrentEventUID;
}
