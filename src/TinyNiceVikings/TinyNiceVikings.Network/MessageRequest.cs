using Spring.Comms;

namespace TinyNiceVikings.Network;

internal class MessageRequest
{
	public int BuildNumber;

	public string MainUID;

	public SocialType socialtype;

	internal static string GetSocialTypeToString(SocialType socialtype)
	{
		string text = "None";
		return socialtype switch
		{
			SocialType.Pixona => "Pixona", 
			SocialType.Facebook => "Facebook", 
			SocialType.Vikings_UID => "Local GUID", 
			SocialType.PhoneNumber => "Phone NUmber", 
			_ => null, 
		};
	}

	public MessageRequest(int _BuildNumber, string _MainUID, SocialType _socialtype)
	{
		BuildNumber = _BuildNumber;
		MainUID = _MainUID;
		socialtype = _socialtype;
	}
}
