using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.Swipe;

internal class SwipeDot : GameObject
{
	private const float BLINK_INTERVAL = 0.1f;

	public static bool bGradable = false;

	public float fCollisionHeight;

	public float fDesiredTime = 0f;

	public float fRadius = 10f;

	public float fScoreWeightage = 0f;

	public float fInputThreshold = 0f;

	public bool bGraded;

	public Color cColor;

	public float fScore = 0f;

	public bool bToBlink = false;

	public Vector2 vInitialPos;

	public float fTargetPosY;

	public float fPhaseAngle = 0f;

	public float fAdditionalScale = 1f;

	public float fAdditionalTargetScale = 1f;

	public float fAdditionalTargetScaleDelay = 0f;

	public float fScaleSpeed = 10f;

	private Vector2 prevInputPosition = default(Vector2);

	private GameObject flashSprite;

	private float fFlashAlpha = 0f;

	private float fBlinkElapsed = 0f;

	private float fPrevElapsed = 3.4028235E+38f;

	public Vector2 vDir;

	public Vector2 CenterPt
	{
		get
		{
			float num = (float)DrawRect.Width * 0.5f;
			float num2 = (num - DrawOrigin.X) * scale;
			return vLocation + vDir * num2;
		}
	}

	public SwipeDot(float posX, float posY, float radius, float scoringWeight, float inputThreshold)
	{
		vLocation = default(Vector2);
		DrawRect = SwipeData.GetRectange(SwipeData.SPRITE.ARROW);
		DrawOrigin = new Vector2(5f, (float)DrawRect.Height * 0.5f);
		Rotation = (float)Math.PI;
		flashSprite = new GameObject();
		flashSprite.DrawRect = DrawRect;
		flashSprite.SetDrawOriginToCentre();
		flashSprite.Rotation = Rotation;
		vDir = new Vector2(1f, 0f);
		SpecialMathHelpers.RotateVector(ref vDir, Rotation);
		fRadius = radius;
		fScore = 0f;
		fScoreWeightage = scoringWeight;
		fInputThreshold = inputThreshold;
		Set(posX, posY);
		Reset();
		fCollisionHeight = fRadius * 4f;
		scale = 2f * fRadius / (float)DrawRect.Height;
	}

	public void Reset()
	{
		bGraded = false;
		cColor = Color.White;
		fScore = 0f;
		fBlinkElapsed = 0f;
		prevInputPosition.X = -1000f;
	}

	public void ResetBlinkElapsed()
	{
		fBlinkElapsed = 0f;
	}

	public void Update(float DeltaTime)
	{
		fFlashAlpha -= 5f * DeltaTime;
		if (fFlashAlpha < 0f)
		{
			fFlashAlpha = 0f;
		}
		if (bToBlink)
		{
			fBlinkElapsed += DeltaTime;
			if (fBlinkElapsed > 0.2f)
			{
				fBlinkElapsed -= 0.2f;
			}
		}
		fAdditionalScale += fScaleSpeed * DeltaTime * (fAdditionalTargetScale - fAdditionalScale);
		vLocation.Y += 10f * DeltaTime * (fTargetPosY - vLocation.Y);
	}

	public void Set(float posX, float posY)
	{
		vInitialPos = new Vector2(posX, posY);
		vLocation.X = posX;
		vLocation.Y = posY;
		fTargetPosY = posY;
		flashSprite.vLocation.X = posX;
		flashSprite.vLocation.Y = posY;
		flashSprite.scale = 2.5f * fRadius;
	}

	public bool IsSwipedAcross(float posX, float posY)
	{
		bool result = true;
		if (posX > prevInputPosition.X)
		{
			result = false;
		}
		float num = Math.Abs(posY - vLocation.Y);
		if (num > fCollisionHeight)
		{
			result = false;
		}
		if (!(posX <= CenterPt.X) || !(prevInputPosition.X > CenterPt.X))
		{
			result = false;
		}
		prevInputPosition.X = posX;
		prevInputPosition.Y = posY;
		return result;
	}

	public bool IsOverlapping(float posX, float posY)
	{
		float num = fRadius * 1.25f;
		float num2 = Math.Abs(posX - CenterPt.X);
		float num3 = Math.Abs(posY - CenterPt.Y);
		if (num2 <= num && num3 <= fCollisionHeight)
		{
			return true;
		}
		return false;
	}

	public void Flash()
	{
		fFlashAlpha = 0.5f;
	}

	public bool IsFlashing()
	{
		return fFlashAlpha != 0f;
	}

	public float ComputeScore(float fElapsed, float touchPosX, float touchPosY)
	{
		if (!bGradable)
		{
			return 0f;
		}
		if (bGraded)
		{
			return fScore;
		}
		bool flag = false;
		float num = fDesiredTime - fInputThreshold;
		float num2 = fDesiredTime + fInputThreshold;
		if (!bGraded && (IsSwipedAcross(touchPosX, touchPosY) || IsOverlapping(touchPosX, touchPosY)))
		{
			flag = true;
		}
		float val = Math.Abs(fElapsed - fDesiredTime);
		float num3 = fInputThreshold;
		val = Math.Max(0f, Math.Min(num3, val));
		float num4 = 1f - val / num3;
		if (flag)
		{
			cColor = Color.Lerp(Color.Red, Color.Green, num4);
			bGraded = true;
			fScore = FlattenScore(num4);
		}
		else
		{
			fScore = 0f;
		}
		fPrevElapsed = fElapsed;
		return fScore;
	}

	private float FlattenScore(float unflattenedScore)
	{
		if (unflattenedScore < 0.2f)
		{
			return 0f;
		}
		if (unflattenedScore < 0.5f)
		{
			return 0.3f;
		}
		if (unflattenedScore < 0.8f)
		{
			return 0.7f;
		}
		return 1f;
	}

	public void DrawCircle(SpriteBatch spriteBatch, float dotScale, float alpha)
	{
		Texture2D texture = SwipeData.GetTexture(SwipeData.SPRITE.ARROW);
		Rotation = SpecialMathHelpers.GetRadianFromDirectionalVector(vDir);
		flashSprite.scale = 1.55f * scale;
		flashSprite.Draw(spriteBatch, texture, CenterPt, flashSprite.scale, Rotation, DrawInToRectangle: true, DrawRect, fFlashAlpha, Color.White, flashSprite.DrawOrigin);
		if (fBlinkElapsed > 0.1f && bToBlink)
		{
			alpha = 1f;
		}
		Vector2 location = vLocation;
		location.Y += SwipeBar.PositionalOffsetY;
		Draw(spriteBatch, texture, location, scale * fAdditionalScale, Rotation, DrawInToRectangle: true, DrawRect, alpha, cColor, DrawOrigin);
	}
}
