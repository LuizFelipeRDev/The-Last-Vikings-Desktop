using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene.ShotThree;

internal class SeaS3 : GameObject
{
	public SeaS3()
	{
		DrawRect = new Rectangle(0, 231, 750, 138);
		DrawOrigin.X = DrawRect.Width;
		DrawOrigin.Y = DrawRect.Height;
		vLocation = new Vector2(1024f, IntroCutSceneManager.CUtSCeneBottom);
		scale = 2f;
		vLocation.X += 300f;
	}

	public void UpdateSeaS3()
	{
	}

	public void DrawSeaS3(SpriteBatch pointspritebatch, Vector2 WaterOffset)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, WaterOffset);
	}
}
