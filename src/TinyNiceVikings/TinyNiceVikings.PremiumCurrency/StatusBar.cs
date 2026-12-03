using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.PremiumCurrency;

internal class StatusBar
{
	private LerpHandler_Float lerper;

	private HacksilverAndLootBarDisplay lootdisplay;

	public bool isExiting = false;

	internal static bool ForceExit;

	public StatusBar(Player player)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 1f, ForceResetSpeed: true);
		lootdisplay = new HacksilverAndLootBarDisplay(player, _premiumDisplayMode: true);
	}

	public void StartExit()
	{
		if (lerper.TargetValue != 512f)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 512f, 2f, ForceResetSpeed: true);
			isExiting = true;
		}
	}

	public void UpdateStatusBar(float DeltaTime, Player player)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		lootdisplay.UpdateHacksilverAndLootDisplay(player);
	}

	public void DrawStatusBar(SpriteBatch pointspritebatch)
	{
		if (ForceExit)
		{
			StartExit();
			ForceExit = false;
		}
		if (lerper.Value < 512f)
		{
			lootdisplay.DrawHacksilverAndLootDisplay(pointspritebatch, new Vector2(10f, 727f + lerper.Value));
		}
	}
}
