using System.Collections.Generic;
using Spring.Comms;

namespace SpringSocial.SocialPlatforms;

public class SocialPlatformManager
{
	public delegate void Del_GotListOfPlayersFromSocialPlatform(List<SocialPair> SocialPairsReturnedFromPlatform, ServerCommunicationErrorType errortype);

	public List<SocialPair> SocialPairsReturnedFromPlatform = new List<SocialPair>();

	public static bool IsGettingPlatformFriends;

	public static ServerCommunicationErrorType LastErrorstatussReturned;

	public void GetFriendsFromSocialPlatform(List<SocialType> platformsToGet, SocialManagerMain socialManager, out bool RequestStartedSUccessfully)
	{
		RequestStartedSUccessfully = false;
	}

	public List<SocialPair> GetAllFreindsFromRequestedPltforms(out bool StillWaiting, bool ConsumeListOnceReturned = true)
	{
		StillWaiting = false;
		List<SocialPair> result = SocialPairsReturnedFromPlatform;
		if (ConsumeListOnceReturned)
		{
			SocialPairsReturnedFromPlatform = new List<SocialPair>();
		}
		return result;
	}
}
