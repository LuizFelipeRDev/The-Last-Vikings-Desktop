using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene.ShotThree;

internal class Erikkk : GameObject
{
	public Erikkk()
	{
		DrawRect = new Rectangle(513, 0, 481, 108);
		scale = 2f;
		DrawOrigin.Y = DrawRect.Height;
		vLocation.Y = IntroCutSceneManager.CUtSCeneBottom;
	}

	public void UpdateErikkk()
	{
	}

	public void DrawErikkk(SpriteBatch pointspritebatch, Vector2 ErikOffset)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, ErikOffset);
	}
}
