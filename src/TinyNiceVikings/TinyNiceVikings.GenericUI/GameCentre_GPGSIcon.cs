using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class GameCentre_GPGSIcon : GameObject
{
	public GameCentre_GPGSIcon()
	{
		DrawRect = new Rectangle(616, 107, 32, 32);
		SetDrawOriginToCentre();
		scale = 3f;
	}

	public void DrawGameCentre_GPGSIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
