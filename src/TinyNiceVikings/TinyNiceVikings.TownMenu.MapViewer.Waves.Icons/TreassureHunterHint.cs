using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

internal class TreassureHunterHint : GameObject
{
	internal static Rectangle ColoRect = new Rectangle(759, 150, 34, 34);

	public TreassureHunterHint()
	{
		DrawRect = ColoRect;
		scale = 1f;
		SetDrawOriginToCentre();
		vLocation = new Vector2(-32f, 23f);
	}

	public void UpdateTreassureHunterHint(float DeltaTime)
	{
		AlphaCycle(0.6f, 1f, 0.7f);
		UpdateColours(DeltaTime);
	}

	public void DrawTreassureHunterHint(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
	}
}
