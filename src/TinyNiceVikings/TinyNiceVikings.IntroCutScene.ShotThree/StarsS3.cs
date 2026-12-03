using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene.ShotThree;

internal class StarsS3 : GameObject
{
	public StarsS3()
	{
		DrawRect = new Rectangle(0, 602, 750, 98);
		scale = 2f;
		DrawOrigin.X = DrawRect.Width;
		vLocation.Y = IntroCutSceneManager.CutSceneTop;
		vLocation.X = Sengine.ReferenceScreenRes.X;
	}

	public void UpdateStarsS3()
	{
	}

	public void DrawStarsS3(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, Offset);
	}
}
