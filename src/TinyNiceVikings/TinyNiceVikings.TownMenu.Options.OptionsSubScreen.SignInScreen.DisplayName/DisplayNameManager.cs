using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.DisplayName;

internal class DisplayNameManager
{
	private bool Exiting;

	private SubScreenTitle subscreenheading;

	private NewNameTable newnametable;

	public backButtonHandler backbuttonhandler;

	private DisplayNameBTNS displaynamebuttons;

	private CurrentDisplayName displayname;

	internal static bool NameWasChanged = false;

	public DisplayNameManager(Player player)
	{
		subscreenheading = new SubScreenTitle(SignInSCreenState.EditName);
		newnametable = new NewNameTable(_Male: true, _Female: true, player);
		backbuttonhandler = new backButtonHandler();
		displaynamebuttons = new DisplayNameBTNS();
		displayname = new CurrentDisplayName(player);
	}

	public bool UpdateDisplayNameManager(float DeltaTime, Player player, Vector2 Offset)
	{
		if (newnametable.UpdateNewNameTable(DeltaTime, player))
		{
			displaynamebuttons.NameSelected();
		}
		bool flag = backbuttonhandler.UpdatebackButtonHandler(DeltaTime, player, Offset);
		if (!Exiting && flag)
		{
			Exiting = true;
			displaynamebuttons.Exit();
		}
		else
		{
			flag = false;
		}
		displaynamebuttons.UpdateDisplayNameBTNS(DeltaTime, out var PressedSwitch, player, out var PressedUseThisName, Offset);
		if (PressedUseThisName && !string.IsNullOrEmpty(newnametable.SelectedString))
		{
			player.socialData.SetDisplayNameFromOutSide(newnametable.SelectedString);
			NameWasChanged = true;
			displayname.SwitchDisplayName(player);
		}
		if (PressedSwitch)
		{
			newnametable.Switch();
			displaynamebuttons.Switch();
		}
		displayname.UpdateCurrentDisplayName(DeltaTime);
		return flag;
	}

	public void DrawDisplayNameManager(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		subscreenheading.DrawSubScreenTitle(LateralOffset, pointspritebatch);
		backbuttonhandler.DrawbackButtonHandler(pointspritebatch);
		newnametable.DrawNewNameTable(pointspritebatch, LateralOffset);
		displayname.DrawCurrentDisplayName(pointspritebatch, LateralOffset);
		displaynamebuttons.DrawDisplayNameBTNS(pointspritebatch);
	}
}
