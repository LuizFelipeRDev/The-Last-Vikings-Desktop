using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Localization;
using TinyNiceVikings.Audio;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class ProgressHeader : GameObject
{
	private string TextToDraw;

	private string BestText;

	private GameObject NewBestRun;

	public NumberLerp numberlerper;

	private bool Showbest;

	private float SFXTimer;

	public float Percentage;

	private float MasterValue;

	public ProgressHeader(bool NewBest, Player player)
	{
		numberlerper = new NumberLerp();
		numberlerper.SetBasicNumberAndTarget(player.livestats.CurrentDistainceForRun, 2f);
		MasterValue = player.livestats.CurrentDistainceForRun;
		numberlerper.SetNewValue(0);
		SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		TextToDraw = Localization.GetText(1540);
		scale = 4f;
		vLocation = new Vector2(0f, -50f);
		Vector2 vector = SpringFontUtil.MeasureString(TextToDraw + (int)numberlerper.CurrentTransitioningValue, AssetContainer.PixelFont);
		vLocation.X -= vector.X * scale * 0.5f;
		if (NewBest && player.stats.GetBestDistance_DisplayInt() > 0)
		{
			BestText = Localization.GetText(354);
			Showbest = true;
			NewBestRun = new GameObject();
			NewBestRun.SetAllColours(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
			SetAllColours(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
			NewBestRun.vLocation = new Vector2(0f, -100f);
			vector = SpringFontUtil.MeasureString(BestText, AssetContainer.PixelFont);
			NewBestRun.vLocation.X -= vector.X * scale * 0.5f;
		}
		Percentage = 1f;
	}

	public void UpdateProgressHeader(float DeltaTime, XPStateManager xpstatemanager)
	{
		if (Showbest)
		{
			NewBestRun.AlphaCycle(0.3f, 1f, 0.6f);
			NewBestRun.UpdateColours(DeltaTime);
		}
		if (xpstatemanager.State_BarAndCounterAreUpdating)
		{
			if (numberlerper.UpdateNumberLerp(DeltaTime) && SFXTimer <= 0f)
			{
				SoundEffectsManager.PlaySpecificSound(SoundEffectType.PopSoundForgettingXP);
				SFXTimer = 0.1f;
			}
			SFXTimer -= DeltaTime;
			if (xpstatemanager.SetAutoCompleteBar)
			{
				xpstatemanager.SetAutoCompleteBar = false;
				numberlerper.CurrentTransitioningValue = 0f;
				numberlerper.CurrentTargetValue_DoNotDraw = 0;
			}
			if (!xpstatemanager.BarIsComplete && numberlerper.LerpComplete())
			{
				xpstatemanager.State_BarAndCounterAreUpdating = false;
				xpstatemanager.BarIsComplete = true;
			}
			Percentage = numberlerper.CurrentTransitioningValue / MasterValue;
		}
	}

	public void DrawProgressHeader(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Showbest)
		{
			TextFunctions.DrawTextWithDropShadow(BestText, NewBestRun.scale, NewBestRun.vLocation + Offset, NewBestRun.GetColour(), NewBestRun.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		TextFunctions.DrawTextWithDropShadow(TextToDraw + (int)numberlerper.CurrentTransitioningValue, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
