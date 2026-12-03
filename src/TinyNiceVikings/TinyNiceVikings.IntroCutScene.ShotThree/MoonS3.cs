using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene.ShotThree;

internal class MoonS3 : GameObject
{
	public MoonS3()
	{
		DrawRect = new Rectangle(840, 110, 184, 214);
		scale = 2f;
		DrawOrigin.X = DrawRect.Width;
		DrawOrigin.Y -= 10f;
		vLocation.Y = IntroCutSceneManager.CutSceneTop;
		vLocation.X = Sengine.ReferenceScreenRes.X;
	}

	public void UpdateMoonS3()
	{
	}

	public void DRawMoonS3(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, Offset);
	}
}
