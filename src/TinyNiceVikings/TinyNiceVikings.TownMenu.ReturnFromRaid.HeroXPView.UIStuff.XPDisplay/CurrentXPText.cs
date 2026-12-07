using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

internal class CurrentXPText : GameObject
{
	private string Text;

	private float StartingXPAsFloat;

	private int StartingXP;

	private int MaxXP;

	private int NumberLerperStartVal;

	private LerpHandler_Float scalelerper;

	private Vector3 TextClr;

	private bool PlayerGetsManualAimBonus;

	private Vector2 PositionForSecondString;

	private float SecondLineScale;

	private int SubAssencion_XPLevel;

	private int AsscensionLevel;

	private bool IsReadyToAscend;

	public CurrentXPText(Player player, int NumberLerperStartingValue, float BarCenter)
	{
		NumberLerperStartVal = NumberLerperStartingValue;
		SubAssencion_XPLevel = player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].SubAssencion_XPLevel;
		AsscensionLevel = player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel();
		MaxXP = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, AsscensionLevel, out IsReadyToAscend);
		StartingXP = player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].XP;
		StartingXPAsFloat = StartingXP;
		Text = "XP:";
		TextClr = ColourData.GoldTextColour;
		scalelerper = new LerpHandler_Float();
		SecondLineScale = 4f;
		string text = NumberLerperStartVal + StartingXP + "/" + MaxXP;
		PositionForSecondString = SpringFontUtil.MeasureString(text, AssetContainer.PixelFont);
		PositionForSecondString.X = PositionForSecondString.X * SecondLineScale * -0.5f;
		vLocation.Y = 260f;
		scale = 6f;
		Vector2 vector = SpringFontUtil.MeasureString(Text, AssetContainer.PixelFont);
		vLocation.X -= scale * vector.X * 0.5f;
		PositionForSecondString.X -= vLocation.X;
		vLocation.X += BarCenter;
		SetAllColours(TextClr.X, TextClr.Y, TextClr.Z);
		if (player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel() >= HeroData.MaximumHeroLevel_StartsAtZero)
		{
			IsReadyToAscend = true;
		}
		PlayerGetsManualAimBonus = !player.stats.IsUsingAutoFire;
	}

	public void XPWrap_LevelUp()
	{
		SubAssencion_XPLevel++;
		int xPTarget_ForNextLevel = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, AsscensionLevel, out IsReadyToAscend);
		if (!IsReadyToAscend)
		{
			MaxXP = xPTarget_ForNextLevel;
		}
		StartingXP = 0;
		StartingXPAsFloat = 0f;
	}

	public void UpdateCurrentXPText(int NumberLerperValue, float DeltaTime)
	{
		if (NumberLerperStartVal != NumberLerperValue)
		{
			scalelerper.SetLerp(SetStartingSize: true, 1f, 0f, 4f);
			int num = NumberLerperStartVal - NumberLerperValue;
			if (PlayerGetsManualAimBonus)
			{
				StartingXPAsFloat += (float)num * (1f + HeroXPData.ManualAimXPBonus);
			}
			else
			{
				StartingXPAsFloat += num;
			}
			StartingXP = (int)(StartingXPAsFloat + 0.5001f);
			NumberLerperStartVal = NumberLerperValue;
			if (StartingXP >= MaxXP)
			{
				StartingXP = MaxXP;
				if (IsReadyToAscend)
				{
					SetColours(TargetColoursOnly: false, 0.3f, 0.7f, 0f, 0f, TextClr.X, TextClr.Y, TextClr.Z);
				}
				else
				{
					SetColours(TargetColoursOnly: false, 0.3f, 1f, 1f, 1f, TextClr.X, TextClr.Y, TextClr.Z);
				}
			}
			else
			{
				SetColours(TargetColoursOnly: false, 0.3f, 0.3f, 0.9f, 0f, TextClr.X, TextClr.Y, TextClr.Z);
			}
		}
		UpdateColours(DeltaTime);
		scalelerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawCurrentXPText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(Text, scale * Sengine.ScreenRationReductionMultiplier.Y, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		string stringToDraw = StartingXP + "/" + MaxXP;
		if (IsReadyToAscend)
		{
			stringToDraw = "MAX";
		}
		TextFunctions.DrawTextWithDropShadow(stringToDraw, SecondLineScale * Sengine.ScreenRationReductionMultiplier.Y, vLocation + Offset + new Vector2(PositionForSecondString.X, 40f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
