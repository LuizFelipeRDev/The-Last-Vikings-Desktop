using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay.AvaliableHerosGrid;

internal class FrameFront
{
	private GameObject TopLeft;

	private GameObject TopRight;

	private GameObject Bar;

	private Vector2 BarVscale;

	private Vector2 BaseBarVscale;

	private GameObject LeftSideBar;

	private GameObject RightSideBar;

	private GameObject BaseBar;

	private GameObject BaseTopBar;

	public FrameFront()
	{
		TopLeft = new GameObject();
		TopLeft.DrawRect = new Rectangle(0, 108, 16, 18);
		TopLeft.scale = 3f;
		TopLeft.DrawOrigin.X = TopLeft.DrawRect.Width;
		TopRight = new GameObject();
		TopRight.DrawRect = new Rectangle(83, 108, 16, 18);
		TopRight.scale = 3f;
		TopRight.DrawOrigin.X = 0f;
		Bar = new GameObject();
		Bar.DrawRect = new Rectangle(19, 108, 61, 18);
		Bar.SetDrawOriginToCentre();
		Bar.DrawOrigin.Y = 0f;
		BarVscale = new Vector2(AvailableHeroesBackFrame.FrameWidth / (float)Bar.DrawRect.Width, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Bar.vLocation = new Vector2(512f, 0f);
		TopRight.vLocation = new Vector2(512f + AvailableHeroesBackFrame.FrameWidth * 0.5f, 0f);
		TopLeft.vLocation = new Vector2(512f + AvailableHeroesBackFrame.FrameWidth * -0.5f, 0f);
		LeftSideBar = new GameObject();
		LeftSideBar.DrawRect = new Rectangle(11, 127, 5, 57);
		LeftSideBar.scale = 3f;
		LeftSideBar.DrawOrigin = new Vector2(5f, 0f);
		LeftSideBar.vLocation = TopLeft.vLocation;
		LeftSideBar.vLocation.Y += (float)TopLeft.DrawRect.Height * TopLeft.scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		RightSideBar = new GameObject();
		RightSideBar.DrawRect = new Rectangle(83, 127, 5, 57);
		RightSideBar.scale = 3f;
		RightSideBar.DrawOrigin = new Vector2(0f, 0f);
		RightSideBar.vLocation = TopRight.vLocation;
		RightSideBar.vLocation.Y += (float)TopLeft.DrawRect.Height * TopLeft.scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		BaseBar = new GameObject();
		BaseBar.DrawRect = new Rectangle(12, 186, 75, 23);
		BaseBarVscale = new Vector2((AvailableHeroesBackFrame.FrameWidth + 10f * RightSideBar.scale) / (float)BaseBar.DrawRect.Width, 200f / (float)BaseBar.DrawRect.Height * 0.5f);
		BaseBar.DrawOrigin.Y = BaseBar.DrawRect.Height;
		BaseBar.DrawOrigin.X = (float)BaseBar.DrawRect.Width * 0.5f;
		BaseBar.vLocation = new Vector2(512f, Sengine.ReferenceScreenRes.Y);
		BaseTopBar = new GameObject();
		BaseTopBar.DrawRect = new Rectangle(12, 186, 75, 22);
		BaseTopBar.DrawOrigin.Y = BaseBar.DrawRect.Height;
		BaseTopBar.DrawOrigin.X = (float)BaseBar.DrawRect.Width * 0.5f;
		BaseTopBar.vLocation = new Vector2(512f, Sengine.ReferenceScreenRes.Y - (float)(BaseTopBar.DrawRect.Height * 3));
	}

	public void DrawFrameFront(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Bar.Draw(pointspritebatch, AssetContainer.UISheet, Offset, BarVscale);
		TopRight.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		TopLeft.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		float num = 0f;
		for (int i = 0; i < 4; i++)
		{
			LeftSideBar.Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(0f, num) + Offset);
			RightSideBar.Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(0f, num) + Offset);
			num += (float)LeftSideBar.DrawRect.Height * LeftSideBar.scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		BaseBar.Draw(pointspritebatch, AssetContainer.UISheet, Offset, BaseBarVscale);
		BaseTopBar.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(0f - BaseBarVscale.X, BaseBarVscale.Y));
		TextFunctions.DrawJustifiedText(Localization.GetText(1415), 4f * Sengine.UltraWideSreenDownardsMultiplier, new Vector2(512f, 25f * Sengine.ScreenRatioUpwardsMultiplier.Y) + Offset, new Color(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z), 1f, AssetContainer.PixelFont, pointspritebatch);
	}
}
