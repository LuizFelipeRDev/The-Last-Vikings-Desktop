using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackFullscreenBlackOut;

internal class BlackOut : GameObject
{
	public BlackOut()
	{
		SetAlpha(0f);
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(1f, 0f, 0f);
	}

	public void ActivateNewBlackOut(Vector3 NewColour)
	{
		if (fAlpha == 0f)
		{
			SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 0.9f);
			SetAllColours(NewColour);
		}
		else
		{
			SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0.9f);
			SetColours(TargetColoursOnly: true, 0.3f, NewColour.X, NewColour.Y, NewColour.Z, NewColour.X, NewColour.Y, NewColour.Z);
		}
	}

	public void Deactivate()
	{
		SetAlpha(AlphaTargetOnly: false, 0.4f, fAlpha, 0f);
	}

	public void UpdateBlackOut(float DeltaTime, ref bool _IsActive)
	{
		UpdateColours(DeltaTime);
		if (fAlpha > 0f)
		{
			_IsActive = true;
		}
	}

	public void DrawBlackOut(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
	}
}
