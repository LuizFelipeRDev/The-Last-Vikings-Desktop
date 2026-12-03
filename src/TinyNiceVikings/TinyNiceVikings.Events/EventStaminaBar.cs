using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

namespace TinyNiceVikings.Events;

internal class EventStaminaBar
{
	private StaminaFrame staminaframe;

	private Vector2 Location;

	private string TextToDraw;

	private GameObject gobj;

	public EventStaminaBar(Player player, Vector2 _Location)
	{
		Location = _Location;
		StaminaFrame.ConstructStaminaBar(ref staminaframe, player.evemtstamina.GetStamcap(QuickGet: true), player.evemtstamina.GetCurrentStamina(QuickGet: true));
		TextToDraw = "  ";
		gobj = new GameObject();
		gobj.scale = AssetContainer.TextScaleFour;
		gobj.SetAllColours(ColourData.GoldTextColour);
		gobj.vLocation = new Vector2(-30f, -13f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		gobj.SetAlpha(AlphaTargetOnly: false, 0.5f, 0f, 1f);
	}

	public bool UpdateEventStaminaBar(Player player, float DeltaTime)
	{
		bool result = false;
		bool StminaShouldChange = false;
		TextToDraw = player.evemtstamina.GetNextStaminaString(out StminaShouldChange);
		if (StminaShouldChange)
		{
			result = true;
			player.evemtstamina.CheckStminaAgainstClock();
			StaminaFrame.ConstructStaminaBar(ref staminaframe, player.evemtstamina.GetStamcap(QuickGet: true), player.evemtstamina.GetCurrentStamina(QuickGet: true));
		}
		if (player.evemtstamina.GetCurrentStamina(QuickGet: true) > 0)
		{
			TextToDraw = " ";
		}
		staminaframe.UpdateStaminaFrame(DeltaTime);
		gobj.UpdateColours(DeltaTime);
		return result;
	}

	public void DrawEventStaminaBar(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(TextToDraw, gobj.scale, Offset + Location + gobj.vLocation, gobj.GetColour(), gobj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
		staminaframe.DrawStaminaFrame(pointspritebatch, Offset + Location, 1f);
	}
}
