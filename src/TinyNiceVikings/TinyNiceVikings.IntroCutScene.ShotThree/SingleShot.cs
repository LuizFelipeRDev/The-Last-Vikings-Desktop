using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene.ShotThree;

internal class SingleShot : GameObject
{
	public SingleShot()
	{
		DrawRect = new Rectangle(0, 701, 512, 230);
		SetDrawOriginToCentre();
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
		scale = 2f;
	}

	public void DrawSingleShot(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, Vector2.Zero, scale * Sengine.UltraWideSreenDownardsMultiplier, fAlpha);
	}
}
