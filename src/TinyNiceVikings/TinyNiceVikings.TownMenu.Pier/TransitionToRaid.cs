using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.Pier;

internal class TransitionToRaid
{
	private float Timer;

	public TransitionToRaid()
	{
		MenuPositionHandler.BlockMenuDrag = true;
	}

	public bool UpdateTransitionToRaid(float DeltaTime, PierBoatManager pierboatmanager, Player player)
	{
		bool result = false;
		if (Timer < 0.3f)
		{
			Timer += DeltaTime;
			if (Timer > 0.3f)
			{
				pierboatmanager.SailAway();
			}
		}
		else
		{
			if (TownShortcut_OverrideManager.ForceOpenThisSubMenu == SHOPTYPE.DailyCheckIn)
			{
				result = true;
			}
			Timer += DeltaTime;
			if (RenderMath.TranslateWorldSpaceToScreenSpace(pierboatmanager.boat.BoatPosition - new Vector2(pierboatmanager.boat.FullBoatLength, 0f)).X > Sengine.ReferenceScreenRes.X)
			{
				result = true;
			}
			if (Timer > 4f || (Timer > 1f && player.herostatusinfo.PrimarySelectedHeroID == 0))
			{
				result = true;
			}
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawTransitionToRaid()
	{
	}
}
