using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

internal class levelProgress : GameObject
{
	private int AsscensionLevel;

	private int SubAssencion_XPLevel;

	private int AscendTarget;

	private string TOne;

	private string TTwo;

	private GameObject LevelUpColour;

	public levelProgress(Player player, int HeroIndex)
	{
		SetAllColours(ColourData.GreyTextColour);
		scale = 4f;
		vLocation = new Vector2(512f, 580f);
		AsscensionLevel = player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel();
		SubAssencion_XPLevel = player.herostatusinfo.herostatuses[HeroIndex].SubAssencion_XPLevel;
		AscendTarget = HeroXPData.GetNextAssensionValue(SubAssencion_XPLevel, AsscensionLevel);
		TOne = Localization.GetText(1536);
		TTwo = Localization.GetText(1537);
		LevelUpColour = new GameObject();
		LevelUpColour.vLocation = vLocation;
		LevelUpColour.vLocation.Y -= 200f;
		LevelUpColour.scale = 5f;
		LevelUpColour.SetAlpha(0f);
	}

	public void UpdatelevelProgress(bool LevelledUpThisFrame, float DeltaTime)
	{
		if (LevelledUpThisFrame)
		{
			SubAssencion_XPLevel++;
			LevelUpColour.SetAlpha(AlphaTargetOnly: false, 2f, 1f, 0f);
		}
		LevelUpColour.UpdateColours(DeltaTime);
	}

	public void DrawlevelProgress(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (LevelUpColour.fAlpha > 0f)
		{
			TextFunctions.DrawJustifiedText(Localization.GetText(1538), LevelUpColour.scale, LevelUpColour.vLocation + Offset, LevelUpColour.GetColour(), LevelUpColour.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		}
		TextFunctions.DrawJustifiedText(SubAssencion_XPLevel + 1 + "/" + (AscendTarget + 1), scale * Sengine.UltraWideSreenDownardsMultiplier, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		Offset.Y += 32f;
		TextFunctions.DrawJustifiedText(TOne, 3.5f * Sengine.UltraWideSreenDownardsMultiplier, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		Offset.Y += 27f;
		TextFunctions.DrawJustifiedText(TTwo, 3.5f * Sengine.UltraWideSreenDownardsMultiplier, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
