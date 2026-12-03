using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;

internal class VomitButtonTextManager
{
	private GameObject TextItem;

	private string Cost;

	private GameObject Heading;

	private string HeadingString;

	public bool CanAffordThisGacha;

	private int HackSilvers;

	private QuestionMarkButton questionmarkbutton;

	public VomitButtonTextManager(GachaPair gacha, Player player)
	{
		TextItem = new GameObject();
		TextItem.vLocation = new Vector2(5f, 120f);
		TextItem.scale = 4f * Sengine.UltraWideSreenDownardsMultiplier;
		TextItem.SetAllColours(ColourData.GreyTextColour);
		Cost = gacha.HackSilverCost.ToString() ?? "";
		CheckCost(gacha, player);
		Heading = new GameObject();
		Heading.vLocation = new Vector2(0f, -124f * Sengine.UltraWideSreenDownardsMultiplier);
		Heading.scale = 3f;
		Heading.SetAllColours(ColourData.BrownTextColour);
		GACHATYPE gachaType = gacha.GetGachaType();
		if (gachaType == GACHATYPE.Gold || gachaType == GACHATYPE.PotionSuperior)
		{
			HeadingString = Localization.GetText(1209);
		}
		else if (gachaType == GACHATYPE.Resource)
		{
			HeadingString = Localization.GetText(2034);
		}
		else if (gachaType == GACHATYPE.WeaponOrHero || gachaType == GACHATYPE.Weapon || gachaType == GACHATYPE.Hero)
		{
			HeadingString = Localization.GetText(2035);
		}
		else
		{
			HeadingString = " ";
		}
		questionmarkbutton = new QuestionMarkButton();
	}

	public void CheckCost(GachaPair gacha, Player player)
	{
		if (player.inventory.Gipc() >= gacha.HackSilverCost)
		{
			CanAffordThisGacha = true;
			TextItem.SetAllColours(ColourData.GreyTextColour);
		}
		else
		{
			CanAffordThisGacha = false;
			TextItem.SetAllColours(new Vector3(0.9f, 0.4f, 0.4f));
		}
	}

	public bool UpdateVomitButtonTextManager(float DeltaTime, Player player, Vector2 Offset)
	{
		if (player.player.touchinput.MultiTouchTapArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, questionmarkbutton.vLocation, questionmarkbutton.scale, questionmarkbutton.DrawRect.Width + 10, (float)questionmarkbutton.DrawRect.Height + 10f * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTapArray[0]))
		{
			return true;
		}
		return false;
	}

	public void DrawVomitButtonTextManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Heading.vLocation = new Vector2(0f, -135f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		TextFunctions.DrawJustifiedText(Cost, TextItem.scale, Offset + TextItem.vLocation * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier, TextItem.GetColour(), TextItem.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		questionmarkbutton.vLocation = Heading.vLocation + Offset;
		questionmarkbutton.vLocation.Y -= 5f;
		questionmarkbutton.scale = 3f * Sengine.UltraWideSreenDownardsMultiplier;
		questionmarkbutton.SetDrawOriginToCentre();
		questionmarkbutton.vLocation.X += 90f * Sengine.UltraWideSreenDownardsMultiplier;
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, Vector2.Zero);
		TextFunctions.DrawJustifiedText(HeadingString, Heading.scale * Sengine.UltraWideSreenDownardsMultiplier, Heading.vLocation + Offset, Heading.GetColour(), Heading.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
