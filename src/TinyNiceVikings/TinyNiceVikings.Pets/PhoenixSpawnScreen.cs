using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Pets;

internal class PhoenixSpawnScreen
{
	private ScreenFade screenfade;

	private bool PhoenixRevealIsActive;

	private bool HasActivated;

	private static PhoenixForIntro Phoenix;

	private bool Exiting;

	private GameObject TextObject;

	private LerpHandler_Float lerper;

	public PhoenixSpawnScreen()
	{
		PhoenixRevealIsActive = false;
		HasActivated = false;
		if (Phoenix == null)
		{
			Phoenix = new PhoenixForIntro();
		}
		Exiting = false;
		TextObject = new GameObject();
		TextObject.SetAllColours(ColourData.GoldTextColour);
		TextObject.vLocation = new Vector2(512f, 100f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f);
	}

	public void UpdatePhoenixSpawnScreen(ref float DeltaTime, Player player)
	{
		if (!PhoenixRevealIsActive)
		{
			if (InGamePetManager.SaviourIsActive && !HasActivated)
			{
				screenfade = new ScreenFade(Game1.WHitePixelRect);
				screenfade.BeginCustomFade(FadeToBlack: true, 0.8f);
				PhoenixRevealIsActive = true;
				HasActivated = true;
				Phoenix.Reset();
			}
			return;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		screenfade.UpdateScreenFade(DeltaTime);
		if (Phoenix.UpdatePhoenixForIntro(DeltaTime, player))
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -300f, 3f, ForceResetSpeed: true);
			screenfade.BeginFade(FadeToBlack: false);
			Exiting = true;
		}
		DeltaTime = 0f;
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		if (Exiting && screenfade.fAlpha == 0f)
		{
			PhoenixRevealIsActive = false;
		}
	}

	public void DrawPhoenixSpawnScreen(SpriteBatch pointspritebatch)
	{
		if (PhoenixRevealIsActive)
		{
			screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
			TextFunctions.DrawJustifiedText(Localization.GetText(1286), AssetContainer.TextScaleSix, TextObject.vLocation + new Vector2(0f, lerper.Value), TextObject.GetColour(), TextObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			Phoenix.DrawPhoenixForIntro(pointspritebatch);
		}
	}
}
