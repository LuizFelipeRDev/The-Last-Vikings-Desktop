using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.Network.Social.GameFriendViewer;

internal class CheckBox
{
	private static GameObject BlackBox;

	private static GameObject WhiteBox;

	private static GameObject Tick;

	public bool IsTicked;

	public CheckBox()
	{
		IsTicked = false;
		if (BlackBox == null)
		{
			BlackBox = new GameObject();
			BlackBox.DrawRect = Game1.WHitePixelRect;
			BlackBox.SetDrawOriginToCentre();
			BlackBox.SetAllColours(0f, 0f, 0f);
			WhiteBox = new GameObject();
			WhiteBox.DrawRect = Game1.WHitePixelRect;
			WhiteBox.SetDrawOriginToCentre();
			WhiteBox.SetAllColours(1f, 1f, 1f);
			Tick = new GameObject();
			Tick.DrawRect = staticContainer.BlueTickRect;
			Tick.scale = 3f;
			Tick.SetDrawOriginToCentre();
			Tick.SetAllColours(0f, 0f, 0f);
			BlackBox.scale = 30f;
			WhiteBox.scale = 24f;
			Tick.scale = 2f;
		}
	}

	public void SetTicked(bool TickON)
	{
		IsTicked = TickON;
	}

	public void DrawCheckBox(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BlackBox.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
		WhiteBox.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
		if (IsTicked)
		{
			Tick.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
	}
}
