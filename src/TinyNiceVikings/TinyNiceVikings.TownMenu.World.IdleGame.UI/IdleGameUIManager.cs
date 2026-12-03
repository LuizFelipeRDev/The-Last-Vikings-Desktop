using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.World.IdleGame.UI;

internal class IdleGameUIManager
{
	private IdleCounter idlecounter;

	private IdleReward idlereward;

	internal static float XPos = 750f;

	private LerpHandler_Float lerper;

	public IdleGameUIManager(Player player)
	{
		idlecounter = new IdleCounter();
		idlereward = new IdleReward(player);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -500f, -500f, 3f);
	}

	public void UpdateIdleGameUIManager(float DeltaTime, Player player)
	{
		if (ShortCutmanager.IsInShop || menuStateManager.menustate == MenuState.Title || menuStateManager.menustate == MenuState.ReturnFromRaid || menuStateManager.menustate == MenuState.RoutePicker)
		{
			if (lerper.TargetValue > -500f)
			{
				lerper.SetLerp(SetStartingSize: false, -500f, -500f, 3f, ForceResetSpeed: true);
			}
		}
		else if (lerper.TargetValue < -1f)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f, ForceResetSpeed: true);
		}
		lerper.UpdateLerpHandler(DeltaTime);
		idlecounter.UpdateCounter(player, DeltaTime);
		idlereward.UpdateIdleReward(player, DeltaTime);
	}

	public void DrawIdleGameUIManager(SpriteBatch pointspritebatch)
	{
		if ((menuStateManager.menustate != MenuState.Options || !OptionsManager.IsInSubMenu) && !QuickLinkManager.QuickLinkSubMenuIsActive && lerper.Value > -500f)
		{
			Vector2 offset = new Vector2(0f, lerper.Value);
			idlecounter.DrawIdleCounter(pointspritebatch, offset);
			idlereward.DrawIdleReward(pointspritebatch, offset);
		}
	}
}
