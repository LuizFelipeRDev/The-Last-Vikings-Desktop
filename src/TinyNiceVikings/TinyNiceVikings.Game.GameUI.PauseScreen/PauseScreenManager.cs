using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Audio;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.GameUI.PauseScreen;

internal class PauseScreenManager
{
	public bool GameIsPaused;

	private LerpHandler_Float lerper;

	private GameObject TextObj;

	private bool Unpausing;

	private float MusicVoloume;

	private PauseButton pausebutton;

	public PauseScreenManager()
	{
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.GoldTextColour);
		GameIsPaused = false;
		TextObj.vLocation = new Vector2(512f, 350f);
		Unpausing = false;
		pausebutton = new PauseButton();
		Game1.ForceGamePause = false;
	}

	public void UpdatePauseScreenManager(ref float DeltaTime, Player player)
	{
		if (!GameIsPaused && ((player.player.touchinput.MultiTouchTapArray[0].X > 900f && player.player.touchinput.MultiTouchTapArray[0].Y < 150f) || player.inputmap.BackTapped || Game1.ForceGamePause))
		{
			PauseGame(player);
		}
		if (GameIsPaused)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (lerper.Value == lerper.TargetValue && !Unpausing && (player.inputmap.BackTapped || player.player.touchinput.MultiTouchTapArray[0].X > 0f))
			{
				Game1.ForceGamePause = false;
				lerper.SetLerp(SetStartingSize: false, 0f, -700f, 3f);
				TextObj.SetAlpha(AlphaTargetOnly: true, 0.5f, 1f, 0f);
				Unpausing = true;
			}
			if (Unpausing && lerper.Value < -600f)
			{
				GameIsPaused = false;
				MediaPlayer.Volume = MusicManager.MusicVol;
			}
			DeltaTime = 0f;
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		}
	}

	private void PauseGame(Player player)
	{
		player.player.genericinput.mobilbuttonstate.MobileBackButtonIsTapped = false;
		GameIsPaused = true;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -700f, 0f, 3f);
		MediaPlayer.Volume = 0f;
		Unpausing = false;
		TextObj.SetAlpha(AlphaTargetOnly: false, 0.5f, 0f, 0.8f);
	}

	public void DraePauseScreenManager(SpriteBatch poinspritebatch)
	{
		if (!GameIsPaused)
		{
			pausebutton.DrawPauseB8tton(poinspritebatch);
			return;
		}
		ScreenFade.ForceDrawFade(poinspritebatch, AssetContainer.SpriteSheet, 0.8f);
		TextFunctions.DrawJustifiedText(Localization.GetText(351), 6f, TextObj.vLocation + new Vector2(0f, lerper.Value), TextObj.GetColour(), 1f, AssetContainer.PixelFont, poinspritebatch);
	}
}
