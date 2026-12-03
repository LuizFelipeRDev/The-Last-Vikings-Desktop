using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.GameUI.PauseScreen;

internal class PauseButton : GameObject
{
	private GameObject PauseBar;

	private Vector2 vScala;

	public PauseButton()
	{
		vLocation = new Vector2(1000f, 40f);
		vScala = new Vector2(8f, 24f);
		PauseBar = new GameObject();
		PauseBar.SetAlpha(0.5f);
		PauseBar.DrawRect = Game1.WHitePixelRect;
		PauseBar.SetDrawOriginToCentre();
		PauseBar.vLocation = new Vector2(9f, 0f);
	}

	public void UpdatePauseButton()
	{
		PauseBar.vLocation = new Vector2(15f, 0f);
	}

	public void DrawPauseB8tton(SpriteBatch pointsprutebatch)
	{
		PauseBar.Draw(pointsprutebatch, AssetContainer.SpriteSheet, vLocation, vScala);
		PauseBar.vLocation = -PauseBar.vLocation;
		PauseBar.Draw(pointsprutebatch, AssetContainer.SpriteSheet, vLocation, vScala);
	}
}
