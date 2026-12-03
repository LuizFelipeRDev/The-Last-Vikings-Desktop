using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame.Buttons;
using TinyNiceVikings.TownMenu.NewBoatReveal;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame;

internal class BoatYardPanel : GameObject
{
	private BoatYardBars boatyardbars;

	private BoatYardButtonManager boatyardbuttonmanager;

	public BoatYardPanel(Player player)
	{
		boatyardbuttonmanager = new BoatYardButtonManager(player);
		DrawRect = new Rectangle(601, 379, 209, 131);
		vLocation = new Vector2(512f, Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight);
		vLocation.Y -= 171f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = 0f;
		boatyardbars = new BoatYardBars(player.GetMostRecentlySelectedBoatData(), player.inventory);
	}

	public void UpdateBoatYardFrame(float DeltaTime, Player player, Vector2 Offset, out bool TouchedQuestion)
	{
		boatyardbars.UpdateBoatYardBars();
		if (boatyardbuttonmanager.UpdateBoatYardButtonManager(player.player.touchinput, DeltaTime, player, Offset, out TouchedQuestion))
		{
			boatyardbars = new BoatYardBars(player.GetMostRecentlySelectedBoatData(), player.inventory);
			boatyardbuttonmanager.CheckAllBoatsPurchased(player);
			NewBoatRevealManager.BoatSeatWasPurchased = boatyardbuttonmanager.UsingBuyIconForSeat;
			NewBoatRevealManager.newBoatWasPurchased = boatyardbuttonmanager.UsingBuyForboat;
			if (!Game1.screenfade.FadeActive)
			{
				Game1.screenfade.BeginFade(FadeToBlack: true);
				Game1.nextgamestate = GameState.BoatRevalSetUp;
			}
		}
	}

	public void DrawBoatYardFrame(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		boatyardbars.DrawBoatYardBars(pointspritebatch, vLocation + Offset);
		boatyardbuttonmanager.DrawBoatYardButtonManager(pointspritebatch, Offset);
	}
}
