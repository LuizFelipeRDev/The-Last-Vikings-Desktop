using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeStatsMessageContent : GameObject
{
	private LerpHandler_Float lerper;

	private LerpHandler_Float lerper2;

	private string TopString;

	private string SecondString;

	private string ThirdString;

	private string FourthString;

	private GameObject TextObject;

	private GameObject TextObject2;

	private bool IsLerpingOff;

	private bool Active;

	private bool UsingFourthString;

	public BarricadeStatsMessageContent()
	{
		Active = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 1024f, 3f);
		TextObject = new GameObject();
		TextObject.SetAllColours(ColourData.GoldTextColour);
		TextObject.vLocation = new Vector2(512f, 140f);
		TextObject2 = new GameObject();
		TextObject2.SetAllColours(ColourData.GreyTextColour);
	}

	public void ActivateMessage(int BarricadeHealthRemaining, TownName currenttown, int CurrentWave)
	{
		Active = true;
		IsLerpingOff = false;
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		UsingFourthString = false;
		if (BarricadeHealthRemaining <= 0)
		{
			TopString = Localization.GetText(176);
			SecondString = Localization.GetText(177);
			ThirdString = Localization.GetText(178);
			FourthString = Localization.GetText(179);
			return;
		}
		TopString = Localization.GetText(180);
		int defaultBarricadeSmashCounter = BarricadeSmashData.GetDefaultBarricadeSmashCounter(currenttown, CurrentWave);
		SecondString = string.Format(Localization.GetText(181), BarricadeHealthRemaining, defaultBarricadeSmashCounter);
		ThirdString = Localization.GetText(183);
		UsingFourthString = true;
		FourthString = Localization.GetText(184);
		if (FlagSettings.UsenewTapBarricadeMode)
		{
			SecondString = " ";
			FourthString = Localization.GetText(185);
		}
	}

	public bool UpdateBarricadeStatsMessageContent(float DeltaTime, Player player)
	{
		bool result = false;
		if (Active)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (!IsLerpingOff && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped))
			{
				player.inputmap.ConsumBackButton();
				result = true;
				IsLerpingOff = true;
				lerper.SetLerp(SetStartingSize: false, -1024f, -1024f, 3f, lerper.Value == lerper.TargetValue);
			}
			if (Active && lerper.Value < -1000f)
			{
				Active = false;
			}
		}
		return result;
	}

	public void DrawBarricadeStatsMessageContent(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			Vector2 vector = new Vector2(lerper.Value, 0f);
			TextFunctions.DrawJustifiedText(TopString, 6f * Sengine.UltraWideSreenDownardsMultiplier, TextObject.vLocation + vector, TextObject.GetColour(), TextObject.fAlpha, AssetContainer.PixelFont, pointspritebatch);
			vector.Y += 50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			TextFunctions.DrawJustifiedText(SecondString, 4f * Sengine.UltraWideSreenDownardsMultiplier, TextObject.vLocation + vector, TextObject.GetColour(), TextObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			vector.Y += 30f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			TextFunctions.DrawJustifiedText(ThirdString, 4f * Sengine.UltraWideSreenDownardsMultiplier, TextObject.vLocation + vector, TextObject.GetColour(), TextObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			if (UsingFourthString)
			{
				vector.Y += 45f * Sengine.ScreenRatioUpwardsMultiplier.Y;
				TextFunctions.DrawJustifiedText(FourthString, 4f * Sengine.UltraWideSreenDownardsMultiplier, TextObject.vLocation + vector, TextObject2.GetColour(), TextObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			}
		}
	}
}
