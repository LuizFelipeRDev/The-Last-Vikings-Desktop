using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage.ArmySummary;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class NewBoatHeadingManager
{
	private string Text;

	private string Text2;

	public bool IsAtMaxSeats;

	private Color Clr;

	private BlackBar blackbar;

	private LerpHandler_Float lerper;

	private float Delay;

	public NewBoatHeadingManager(bool WasNewBoat, PlayerBoatData boatdata)
	{
		blackbar = new BlackBar();
		int maximumSeatsForThisBoat = BoatCosts.GetMaximumSeatsForThisBoat(boatdata.ThisBoatType);
		IsAtMaxSeats = false;
		if (WasNewBoat && maximumSeatsForThisBoat == boatdata.SeatsBuilt)
		{
			IsAtMaxSeats = true;
			Text = Localization.GetText(1829);
			Text2 = Localization.GetText(1830);
		}
		else if (WasNewBoat)
		{
			Text = Localization.GetText(1829);
			Text2 = Localization.GetText(1830);
		}
		else
		{
			Text = Localization.GetText(1831);
			Text2 = Localization.GetText(1832);
		}
		Clr = new Color(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
	}

	public void UpdateNewBoatHeadingManager(float DeltaTime)
	{
		Delay += DeltaTime;
		if (Delay > 0.3f)
		{
			blackbar.UpdateBlackBar(DeltaTime);
			lerper.UpdateLerpHandler(DeltaTime);
		}
	}

	public void DrawNewBoatHeadingManager(SpriteBatch pointspritebatch)
	{
		blackbar.DrawBlackBar(pointspritebatch, new Vector2(512f + lerper.Value, -360f));
		TextFunctions.DrawJustifiedText(Text, AssetContainer.TextScaleSix, new Vector2(512f + lerper.Value, 150f), Clr, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		TextFunctions.DrawJustifiedText(Text2, AssetContainer.TextScaleFour, new Vector2(512f + lerper.Value, 200f), Clr, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true);
	}
}
