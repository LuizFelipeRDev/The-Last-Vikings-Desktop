using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat.VideoPortal;

internal class PortalBG : GameObject
{
	private GameObject GlowyHeart;

	private Vector2 vscale;

	public PortalBG(float ParentScale)
	{
		DrawRect = new Rectangle(711, 544, 92, 92);
		vscale = new Vector2(ParentScale, ParentScale);
		SetDrawOriginToCentre();
		GlowyHeart = new GameObject();
		GlowyHeart.DrawRect = new Rectangle(804, 544, 92, 92);
		GlowyHeart.SetDrawOriginToCentre();
	}

	public void UpdatePortalBG(float DeltaTime, Vector2 EntireThingWidth)
	{
		GlowyHeart.AlphaCycle(1.8f, 1f, 0f);
		GlowyHeart.UpdateColours(DeltaTime);
	}

	public void DrawPortalBG(SpriteBatch pointspritebatch, Vector2 Position, Vector2 EntireWidth)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, vscale * EntireWidth);
		GlowyHeart.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, vscale * EntireWidth);
	}
}
