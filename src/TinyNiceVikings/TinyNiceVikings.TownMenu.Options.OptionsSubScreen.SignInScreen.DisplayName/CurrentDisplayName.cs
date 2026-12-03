using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.DisplayName;

internal class CurrentDisplayName : GameObject
{
	private string Name;

	private string Heading;

	public CurrentDisplayName(Player player)
	{
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(770f, 100f);
		Name = player.socialData.GetMainDisplayName();
	}

	public void UpdateCurrentDisplayName(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void SwitchDisplayName(Player player)
	{
		Name = player.socialData.GetMainDisplayName();
		SetColours(TargetColoursOnly: false, 0.4f, 1f, 1f, 1f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void DrawCurrentDisplayName(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Localization.GetText(1686), AssetContainer.TextScaleTwo, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(Name, AssetContainer.TextScaleFour, vLocation + Offset + new Vector2(0f, 35f), GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
