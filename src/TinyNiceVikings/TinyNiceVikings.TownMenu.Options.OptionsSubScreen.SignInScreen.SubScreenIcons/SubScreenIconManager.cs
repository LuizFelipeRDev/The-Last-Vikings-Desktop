using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.SubScreenIcons;

internal class SubScreenIconManager
{
	private List<SocialButton> buttons;

	private bool IsSigninToGC;

	private int IndexOfSignInButton;

	private bool TempBlock;

	public SubScreenIconManager(Player player)
	{
		buttons = new List<SocialButton>();
		SocialButton item = new SocialButton(0, SignInSCreenState.FaceBook, player);
		buttons.Add(item);
		item = new SocialButton(0, SignInSCreenState.GPGS_GAmeCentre, player);
		buttons.Add(item);
		IndexOfSignInButton = buttons.Count - 1;
		item = new SocialButton(0, SignInSCreenState.FriendCode, player);
		buttons.Add(item);
		item = new SocialButton(0, SignInSCreenState.ManageFriends, player);
		buttons.Add(item);
		item = new SocialButton(0, SignInSCreenState.EditName, player);
		buttons.Add(item);
		item = new SocialButton(0, SignInSCreenState.ManageData, player);
		buttons.Add(item);
		IsSigninToGC = SpringCenterManager.Instance().IsSignedIn();
	}

	public SignInSCreenState UpdateSubScreenIconManager(Player player, float DeltaTime, Vector2 Offset)
	{
		SignInSCreenState result = SignInSCreenState.None;
		TempBlock = false;
		if (player.gpgs_gc_SilentLogIng.IsBusy_BlockOtherSTuff)
		{
			TempBlock = true;
		}
		for (int i = 0; i < buttons.Count; i++)
		{
			if (buttons[i].UpdateSocialButton(player, Offset, TempBlock))
			{
				result = buttons[i].SignInSCreenType;
			}
		}
		if (!IsSigninToGC && SpringCenterManager.Instance().IsSignedIn())
		{
			IsSigninToGC = true;
			SocialButton value = new SocialButton(0, SignInSCreenState.GPGS_GAmeCentre, player, TempOverrideForHasThisID: true);
			buttons[IndexOfSignInButton] = value;
		}
		return result;
	}

	public void DrawSubScreenIconManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].DrawSocialButton(pointspritebatch, Offset);
		}
	}
}
