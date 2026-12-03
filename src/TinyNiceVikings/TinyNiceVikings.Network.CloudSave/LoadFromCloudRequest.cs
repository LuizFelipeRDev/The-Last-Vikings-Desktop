using Spring.Comms;

namespace TinyNiceVikings.Network.CloudSave;

internal class LoadFromCloudRequest
{
	public string Player_UID;

	public SocialType STypes;

	public LoadFromCloudRequest(string _Player_UID, SocialType inSTypes)
	{
		Player_UID = _Player_UID;
		STypes = inSTypes;
	}
}
