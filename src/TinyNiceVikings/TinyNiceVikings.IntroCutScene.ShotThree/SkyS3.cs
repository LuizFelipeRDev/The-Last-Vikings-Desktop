using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene.ShotThree;

internal class SkyS3 : GameObject
{
	public SkyS3()
	{
		DrawRect = new Rectangle(0, 371, 750, 230);
		scale = 2f;
		DrawOrigin.X = DrawRect.Width;
		vLocation.Y = IntroCutSceneManager.CutSceneTop;
		vLocation.X = Sengine.ReferenceScreenRes.X;
	}

	public void UpdateSkyS3()
	{
	}

	public void DrawSkyS3(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, Offset);
	}
}
