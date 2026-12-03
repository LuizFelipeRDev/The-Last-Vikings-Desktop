using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class WaterTrailParticle : GameObject
{
	private Vector2 FADING_MINMAX_SPEED = new Vector2(0.5f, 1f);

	private const float MAX_ALPHA = 0.4f;

	private float STANDARD_SCALE;

	private Color START_COLOR = new Color(254, 67, 18);

	private Color END_COLOR = new Color(255, 247, 95);

	private float fadingSpeed = 1f;

	private Color startColor;

	private Color endColor;

	public WaterTrailParticle(float _scale = 35f)
	{
		DrawRect = ParticleData.GetRectangle(ParticleData.SPRITE.WATER_TRAIL);
		DrawOrigin.X = DrawRect.Width;
		DrawOrigin.Y = DrawRect.Height;
		fAlpha = 0f;
		STANDARD_SCALE = (scale = _scale);
		bActive = false;
	}

	public void Spawn(Vector2 position, float scaleMod = 1f, TRAILCOLOURTYPE trailcolourtype = TRAILCOLOURTYPE.None)
	{
		bActive = true;
		fAlpha = 0.4f;
		vLocation = position;
		fadingSpeed = FADING_MINMAX_SPEED.X + (float)Game1.Rnd.NextDouble() * (FADING_MINMAX_SPEED.Y - FADING_MINMAX_SPEED.X);
		scale = scaleMod * STANDARD_SCALE;
		switch (trailcolourtype)
		{
		case TRAILCOLOURTYPE.OrangeBoost:
			startColor = START_COLOR;
			endColor = END_COLOR;
			break;
		case TRAILCOLOURTYPE.PurpleHeroEffect:
			startColor = new Color(ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
			endColor = END_COLOR;
			break;
		default:
			startColor = Color.White;
			endColor = Color.White;
			break;
		}
	}

	public void UpdateParticle(float DeltaTime)
	{
		if (bActive)
		{
			fAlpha -= fadingSpeed * DeltaTime;
			Color color = Color.Lerp(startColor, endColor, 1f - fAlpha / 0.4f);
			SetAllColours((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f);
			if (fAlpha < 0f)
			{
				fAlpha = 0f;
				bActive = false;
			}
		}
	}

	public void DrawParticle(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, ParticleData.GetTexture(ParticleData.SPRITE.WATER_TRAIL));
		}
	}
}
