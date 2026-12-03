namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC;

internal class GoogleFriends
{
	internal static SpringCenterManager.FriendData[] GCfriends;

	private static bool Waiting;

	internal static bool HasAssignedGoogleFiends;

	internal static bool StartSynchingFriends(Player player)
	{
		bool result = false;
		if (GCfriends == null && SpringCenterManager.Instance().IsSignedIn() && !Waiting)
		{
			result = true;
			Waiting = true;
			SpringCenterManager.Instance().LoadFriendsData(CallBackWhenFreindsFound);
		}
		return result;
	}

	internal static bool UpdateGoogleFriends(Player player)
	{
		return Waiting;
	}

	internal static void CallBackWhenFreindsFound(SpringCenterManager.FriendData[] _friends)
	{
		GCfriends = _friends;
		Waiting = false;
	}
}
