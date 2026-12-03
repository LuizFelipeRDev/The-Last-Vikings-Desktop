using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;

internal class FriendCodeManager
{
	private SubScreenTitle subscreenheading;

	private NoPixonaID nopixona;

	private HasPixonaID_FriendCodeView haspixonaview;

	private bool UsingNoPixona;

	public FriendCodeManager(Player player)
	{
		UsingNoPixona = false;
		subscreenheading = new SubScreenTitle(SignInSCreenState.FriendCode);
		if (!player.socialData.HasPixonaID)
		{
			nopixona = new NoPixonaID();
			UsingNoPixona = true;
		}
		else
		{
			haspixonaview = new HasPixonaID_FriendCodeView(player);
		}
	}

	public bool UpdateFriendCodeManager(Vector2 LateralOffset, Player player, float DeltaTime)
	{
		bool flag = false;
		if (UsingNoPixona)
		{
			return nopixona.UpdateNoPixonaID(DeltaTime, LateralOffset, player);
		}
		return haspixonaview.UpdateHasPixonaID_FriendCodeView(player, LateralOffset, DeltaTime);
	}

	public void DrawFriendCodeManager(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		subscreenheading.DrawSubScreenTitle(LateralOffset, pointspritebatch);
		if (UsingNoPixona)
		{
			nopixona.DrawNoPixonaID(LateralOffset, pointspritebatch);
		}
		else
		{
			haspixonaview.DrawHasPixonaID_FriendCodeView(LateralOffset, pointspritebatch);
		}
	}
}
