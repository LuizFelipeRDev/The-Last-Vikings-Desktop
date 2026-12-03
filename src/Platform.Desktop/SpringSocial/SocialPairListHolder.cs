using System.Collections.Generic;
using Spring.Comms;

namespace SpringSocial.User;

public class SocialPairListHolder
{
	private List<SocialPair> socials;

	public string PrimaryDisplayName;

	public SocialManager_SocialType_Deprecate SourceOfDisplayName;

	public bool DisplayNameHasBeenUploadedToServer;

	public SocialPairListHolder()
	{
		PrimaryDisplayName = "";
		SourceOfDisplayName = SocialManager_SocialType_Deprecate.None;
		socials = new List<SocialPair>();
	}

	public bool HasPixID()
	{
		return GetThisSocialPair(SocialType.Pixona, out var _) != null;
	}

	public List<SocialType> GetAllAvaialbleSocials()
	{
		List<SocialType> list = new List<SocialType>();
		for (int i = 0; i < socials.Count; i++)
		{
			list.Add(socials[i].GetThisSocialtype());
		}
		return list;
	}

	public List<SocialPair> GetAllAvaialbleSocialPairs()
	{
		return socials;
	}

	public SocialPair GetThisSocialPair(SocialType socialtype, out bool HasThisSocial)
	{
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].GetThisSocialtype() == socialtype)
			{
				HasThisSocial = true;
				return socials[i];
			}
		}
		HasThisSocial = false;
		return null;
	}

	public void AddSocialType(SocialType socialtype, string DisplayName, string UID, string AccessToken, bool UpdateUIDIfConflicted, Friends.PartyLists partylists, bool GotFromServer = false)
	{
		SocialPair existing = null;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].GetThisSocialtype() == socialtype)
			{
				existing = socials[i];
				break;
			}
		}
		if (existing != null)
		{
			existing.UID = UID;
			existing.SetDisplayName(DisplayName);
			existing.SetAccessTokenForTheFirstTime(AccessToken);
			existing.RegisteredWithServer = GotFromServer;
		}
		else
		{
			SocialPair pair = new SocialPair(socialtype, UID, DisplayName, AccessToken);
			pair.RegisteredWithServer = GotFromServer;
			socials.Add(pair);
		}
		if (!string.IsNullOrEmpty(DisplayName))
		{
			PrimaryDisplayName = DisplayName;
		}
	}
}
