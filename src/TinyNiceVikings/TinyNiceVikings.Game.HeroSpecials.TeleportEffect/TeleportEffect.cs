using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.HeroSpecials.TeleportEffect;

internal class TeleportEffect : GameObject
{
	private Vector2 vScale;

	private float Speed;

	public TeleportEffect(ref float YHeight)
	{
		DrawRect = Game1.WHitePixelRect;
		vScale = new Vector2(0f, Game1.Rnd.Next(40, 110));
		vScale.Y *= 0.3f;
		vScale.Y = (int)vScale.Y;
		vLocation.X = Sengine.ReferenceScreenRes.X;
		vLocation.Y = YHeight;
		YHeight += vScale.Y;
		Speed = vScale.Y;
		Speed *= 120f;
		bActive = true;
		DrawOrigin.X = 1f;
		SetColours(TargetColoursOnly: false, Speed / Sengine.ReferenceScreenRes.X, ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z, 1f, 1f, 1f);
		fRed *= (float)Game1.Rnd.Next(100, 120) * 0.01f;
		fBlue *= (float)Game1.Rnd.Next(100, 120) * 0.01f;
		fGreen *= (float)Game1.Rnd.Next(100, 120) * 0.01f;
	}

	public void UpdateTeleportEffect(float DeltaTime)
	{
		if (bActive)
		{
			vScale.X += Speed * DeltaTime;
			if (vScale.X > Sengine.ReferenceScreenRes.X)
			{
				bActive = false;
			}
		}
		UpdateColours(DeltaTime);
	}

	public void DrawTeleportEffect(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, vScale);
	}
}
