using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.PhoenixBar;

internal class PhoenixBarManager
{
	private StaminaFrame frame;

	private GameObject PheonixFeather;

	private Vector2 Pos;

	private bool WillDraw;

	public TextFrame textfram;

	public PhoenixBarManager(Player player, Vector2 BBPosition, bool IsShowingShootingHint)
	{
		Pos = new Vector2(500f, BBPosition.Y);
		StaminaFrame.ConstructStaminaBar(ref frame, 5, player.petinventory.PhoenixCharge.GetUnvallidatedValue());
		PheonixFeather = new GameObject();
		PheonixFeather.DrawRect = new Rectangle(1007, 682, 17, 17);
		PheonixFeather.SetDrawOriginToCentre();
		PheonixFeather.scale = 3f;
		PheonixFeather.vLocation.X = -52f;
		bool IsAutoDefender;
		bool flag = WillPheonixAutoActivate(player, out IsAutoDefender);
		if (flag && IsAutoDefender)
		{
			WillDraw = false;
		}
		else
		{
			WillDraw = true;
		}
		if (IsShowingShootingHint)
		{
			WillDraw = false;
		}
		textfram = new TextFrame();
	}

	internal static bool WillPheonixAutoActivate(Player player, out bool IsAutoDefender)
	{
		bool result = false;
		IsAutoDefender = false;
		int unvallidatedValue = player.petinventory.PhoenixCharge.GetUnvallidatedValue();
		if (player.trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: false, out var _) < 5 && RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
		{
			result = true;
			IsAutoDefender = true;
		}
		else if (unvallidatedValue >= 5)
		{
			bool VallidationSucceeded = false;
			if (player.petinventory.PhoenixCharge.GetvallidateValue(ref VallidationSucceeded) >= 5)
			{
				result = true;
			}
		}
		return result;
	}

	public void UpdatePhoenixBarManager(float DeltaTime, Player player, Vector2 Offset)
	{
		if (!WillDraw || !(player.player.touchinput.MultiTouchTapArray[0].X > 0f))
		{
			return;
		}
		if (textfram.bActive)
		{
			if (MathStuff.CheckPointCollision(CollisionFromCentre: true, Pos + Offset, 1f, 600f, 80f * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTapArray[0]))
			{
				textfram.bActive = !textfram.bActive;
			}
		}
		else if (MathStuff.CheckPointCollision(CollisionFromCentre: true, Pos + Offset, 1f, 180f, 70f * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTapArray[0]))
		{
			textfram.bActive = !textfram.bActive;
		}
	}

	public void DrawPhoenixBarManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (WillDraw)
		{
			Offset += Pos;
			if (textfram.bActive)
			{
				textfram.DrawTextFrame(pointspritebatch, Offset);
				return;
			}
			PheonixFeather.Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
			frame.DrawStaminaFrame(pointspritebatch, Offset, 1f);
		}
	}
}
