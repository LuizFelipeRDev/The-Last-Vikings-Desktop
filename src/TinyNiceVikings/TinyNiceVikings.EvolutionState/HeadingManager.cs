using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;

namespace TinyNiceVikings.EvolutionState;

internal class HeadingManager : GameObject
{
	private string TextToWrite;

	private LerpHandler_Float lerper;

	private bool Started;

	private float Timer;

	private GameObject BG;

	private Vector2 BGVscale;

	private UITextButton btn;

	private LerpHandler_Float BTNLerper;

	private bool HasStartedExit;

	public HeadingManager()
	{
		TextToWrite = HeroNames.GetHeroTypeToString((HEROTYPE)LevelUpViewManager.HeroIDForEvolve);
		TextToWrite += " EVOLVED!";
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f);
		vLocation = new Vector2(512f, 100f);
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextScaleSix;
		TextToWrite = TextToWrite.ToUpper();
		BG = new GameObject();
		BG.DrawRect = Game1.WHitePixelRect;
		BG.SetAllColours(0f, 0f, 0f);
		BG.vLocation = new Vector2(512f, vLocation.Y);
		BGVscale = new Vector2(1024f, 100f);
		BG.SetDrawOriginToCentre();
		BG.SetAlpha(0.7f);
		BG.vLocation.Y = vLocation.Y - 7f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		btn = ButtonGetter.GetOKButton();
		BTNLerper = new LerpHandler_Float();
		BTNLerper.SetLerp(SetStartingSize: true, 250f, 0f, 3f);
	}

	public void Start()
	{
		Started = true;
	}

	public void UpdateHeadingManager(float DeltaTime, Player player)
	{
		if (!Started)
		{
			return;
		}
		Timer += DeltaTime;
		if (!(Timer > 1f))
		{
			return;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		if (Timer > 1.4f)
		{
			BTNLerper.UpdateLerpHandler(DeltaTime);
			if (BTNLerper.Value == 0f && btn.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f) && !HasStartedExit)
			{
				HasStartedExit = true;
				Game1.screenfade.BeginFade(FadeToBlack: true);
				Game1.nextgamestate = GameState.Menu;
			}
		}
	}

	public void DrawHeadingManager(SpriteBatch pointspritebatch)
	{
		BG.Draw(pointspritebatch, AssetContainer.SpriteSheet, new Vector2(0f, lerper.Value), BGVscale);
		TextFunctions.DrawJustifiedText(TextToWrite, scale, vLocation + new Vector2(0f, lerper.Value), GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		btn.DrawButton(pointspritebatch, new Vector2(BTNLerper.Value, 0f));
	}
}
