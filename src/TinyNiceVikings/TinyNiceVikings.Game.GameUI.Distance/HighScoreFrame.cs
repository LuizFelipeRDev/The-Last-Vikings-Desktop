using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class HighScoreFrame : GameObject
{
	public Vector2 MainThingScale;

	private GameObject MainTransparentBit;

	private GameObject SideBar;

	private Vector2 SideBarScale;

	private Vector2 BottomScale;

	private GameObject BottomBar;

	public HighScoreFrame()
	{
		MainThingScale = new Vector2(250f, 55f);
		MainTransparentBit = new GameObject();
		MainTransparentBit.vLocation = new Vector2(0f, 28f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		MainTransparentBit.SetAllColours(0f, 0f, 0f);
		MainTransparentBit.SetAlpha(AlphaTargetOnly: false, 0f, 0.7f, 0.7f);
		MainTransparentBit.DrawRect = Game1.WHitePixelRect;
		SideBar = new GameObject();
		SideBar.SetAllColours(ColourData.StandardDarkerBGEdge.X, ColourData.StandardDarkerBGEdge.Y, ColourData.StandardDarkerBGEdge.Z);
		SideBar.vLocation.X = MainThingScale.X - 1f;
		SideBar.vLocation.Y += MainTransparentBit.vLocation.Y;
		SideBarScale = new Vector2(6f, MainThingScale.Y + 1f);
		SideBar.DrawRect = Game1.WHitePixelRect;
		BottomBar = new GameObject();
		BottomBar.SetAllColours(ColourData.StandardDarkerBGEdge.X, ColourData.StandardDarkerBGEdge.Y, ColourData.StandardDarkerBGEdge.Z);
		BottomBar.vLocation.Y = MainThingScale.Y - 1f;
		BottomScale = new Vector2(MainThingScale.X + 5f, 6f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		BottomBar.vLocation.Y += MainTransparentBit.vLocation.Y;
		BottomBar.DrawRect = Game1.WHitePixelRect;
	}

	public void UpdateHighScoreFrame()
	{
	}

	public void DrawHighScoreFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		MainTransparentBit.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, MainThingScale);
		SideBar.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, SideBarScale);
		BottomBar.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, BottomScale);
	}
}
