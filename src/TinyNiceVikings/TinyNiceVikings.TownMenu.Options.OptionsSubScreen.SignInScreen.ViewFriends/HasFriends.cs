using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Network.Social.GameFriendViewer;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.ViewFriends;

internal class HasFriends
{
	private GameFriendViewerManager friendviewer;

	public HasFriends(Player player)
	{
		friendviewer = new GameFriendViewerManager(player, FRIENDSLISTVIEWERTYPE.SelectPeopleToSendMessageTo_ForPartySelect, 0);
	}

	public bool UpdateHasFriends(Player player, float DeltaTime, Vector2 LateralOffset)
	{
		bool result = false;
		if (LateralOffset.X == 0f)
		{
			result = friendviewer.UpdateGameFriendViewerManager(DeltaTime, player);
		}
		return result;
	}

	public void DrawHasFriends(SpriteBatch pointspritebatch)
	{
		friendviewer.DrawGameFriendViewerManager(pointspritebatch);
	}
}
