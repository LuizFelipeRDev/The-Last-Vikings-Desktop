using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.ViewFriends;

internal class ViewFriendsManager
{
	private bool Exiting;

	private NoFriends nofriends;

	private HasFriends hasfriends;

	private bool UsingNoFriends;

	private SubScreenTitle subscreenheading;

	public ViewFriendsManager(Player player)
	{
		UsingNoFriends = false;
		if (player.friendslist.friends.Count == 0)
		{
			nofriends = new NoFriends(player);
			UsingNoFriends = true;
		}
		else
		{
			hasfriends = new HasFriends(player);
		}
		subscreenheading = new SubScreenTitle(SignInSCreenState.ManageFriends);
	}

	public bool UpdateViewFriendsManager(float DeltaTime, Player player, Vector2 Offset)
	{
		bool flag = false;
		if (UsingNoFriends)
		{
			return nofriends.UpdateNoFriends(DeltaTime, Offset, player);
		}
		return hasfriends.UpdateHasFriends(player, DeltaTime, Offset);
	}

	public void DrawViewFriendsManager(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		if (UsingNoFriends)
		{
			nofriends.DrawNoFriends(LateralOffset, pointspritebatch);
			subscreenheading.DrawSubScreenTitle(LateralOffset, pointspritebatch);
		}
		else
		{
			hasfriends.DrawHasFriends(pointspritebatch);
		}
	}
}
