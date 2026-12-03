using SEngine;
using Spring.Comms;

namespace TinyNiceVikings;

internal class Friend_tlv : SocialDataBase
{
	public bool SetUpNewFriend(SocialType socialtype, string SocialUID, string DisplayName)
	{
		return AddNewOrExistingID(DisplayName, socialtype, SocialUID);
	}

	public void LoadFriend_tlv(Reader reader)
	{
		LoadSocialDataBase(reader, IsLocalPlayer: false);
	}

	public void SaveFriend_tlv(Writer writer)
	{
		SaveSocialDatabase(writer, IsLocalPlayer: false);
	}

	public void LoadFriend_V35(Reader reader)
	{
		LoadV35(reader);
	}

	public void SaveFriend_V35(Writer writer)
	{
		SaveV35(writer);
	}
}
