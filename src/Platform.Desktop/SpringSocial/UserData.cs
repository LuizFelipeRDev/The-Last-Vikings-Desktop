using SpringSocial.Friends;
using SpringSocial.User;

namespace SpringSocial;

public class UserData
{
	public SocialPairListHolder socialpaircontainer;

	public PartyLists Partylists;

	public UserData()
	{
		socialpaircontainer = new SocialPairListHolder();
		Partylists = new PartyLists();
	}

	public bool HasPixID()
	{
		return socialpaircontainer.HasPixID();
	}

	public string GetMyDisplayNameAsString()
	{
		return socialpaircontainer.PrimaryDisplayName;
	}
}
