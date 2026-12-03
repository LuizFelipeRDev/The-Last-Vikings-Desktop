using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public class BObject
{
	public Vector2 vLocation;

	public float fRed;

	public float fGreen;

	public float fBlue;

	public float fTargetRed;

	public float fTargetGreen;

	public float fTargetBlue;

	public float fAlpha;

	public float fColourTransitionTime;

	public float fTargetAlpha;

	public float fAlphaTransitionTime;

	public float scale;

	public Vector2 DrawOrigin;

	public float Rotation;

	private GameObjectPositionCalculator positioncalculator;

	public Color tempcolor;

	private float ColourDelay;

	public bool IsColourTargetReached()
	{
		bool result = true;
		if (fRed != fTargetRed || fGreen != fTargetGreen || fBlue != fTargetBlue || fAlpha != fTargetAlpha)
		{
			result = false;
		}
		return result;
	}

	public void DeepCopy(GameObject DeepCopyThis)
	{
		vLocation = DeepCopyThis.vLocation;
		fRed = DeepCopyThis.fRed;
		fGreen = DeepCopyThis.fGreen;
		fBlue = DeepCopyThis.fBlue;
		fTargetRed = DeepCopyThis.fTargetRed;
		fTargetGreen = DeepCopyThis.fTargetGreen;
		fTargetBlue = DeepCopyThis.fTargetBlue;
		fAlpha = DeepCopyThis.fAlpha;
		fColourTransitionTime = DeepCopyThis.fColourTransitionTime;
		fTargetAlpha = DeepCopyThis.fTargetAlpha;
		fAlphaTransitionTime = DeepCopyThis.fAlphaTransitionTime;
		scale = DeepCopyThis.scale;
		DrawOrigin = DeepCopyThis.DrawOrigin;
		Rotation = DeepCopyThis.Rotation;
	}

	public void ActivatePositionCalculator_MustCallUpdateBeforeDraw()
	{
		positioncalculator = new GameObjectPositionCalculator();
	}

	public void CalculateWorldOffsetDistancePosition(float ZDepthInverted, Vector2 Offset, bool XOnly = false, bool YOnly = false, bool CheckCull = true)
	{
		positioncalculator.UpdateWorldOffsetDistanceDrawPosition((GameObject)this, Offset, ZDepthInverted, XOnly, YOnly, CheckCull);
	}

	public void CalculatePosition(Vector2 Offset, bool CheckCull = true)
	{
		positioncalculator.SetPositions((GameObject)this, Offset, CheckCull);
	}

	public void CalculateWorldOffsetPosition(Vector2 Offset, bool CheckCull = true)
	{
		positioncalculator.UpdateWorldOffsetDrawPositions((GameObject)this, Offset, Sengine.WorldOriginandScale.Z, CheckCull);
	}

	public void PrecalculatedDraw(SpriteBatch spritebatch, Texture2D texture, Rectangle DrawRect)
	{
		positioncalculator.PrecalculatedDraw(spritebatch, texture, this, DrawRect);
	}

	public void SetColoursToXNAColours(bool TargetColoursOnly, Color cl)
	{
		fTargetRed = (float)(int)cl.R / 255f;
		fTargetGreen = (float)(int)cl.G / 255f;
		fTargetBlue = (float)(int)cl.B / 255f;
		if (!TargetColoursOnly)
		{
			fBlue = fTargetBlue;
			fGreen = fTargetGreen;
			fRed = fTargetRed;
		}
	}

	public void SetDefaults()
	{
		SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
		SetAllColours(1f, 1f, 1f);
	}

	public virtual void SetAlpha(float Alpha)
	{
		fTargetAlpha = Alpha;
		fAlpha = Alpha;
	}

	public virtual void SetAlpha(bool AlphaTargetOnly, float blendTime, float CurrentAlpha, float AlphaTarget)
	{
		fTargetAlpha = AlphaTarget;
		fAlphaTransitionTime = blendTime;
		if (!AlphaTargetOnly)
		{
			fAlpha = CurrentAlpha;
		}
	}

	public Color GetColour()
	{
		return new Color((int)(fRed * 255f), (int)(fGreen * 255f), (int)(fBlue * 255f));
	}

	public Color GetModfiedColour(Vector3 ModifyByTheColor_Zero_to_One)
	{
		return new Color((int)(fRed * ModifyByTheColor_Zero_to_One.X * 255f), (int)(fGreen * ModifyByTheColor_Zero_to_One.Y * 255f), (int)(fBlue * ModifyByTheColor_Zero_to_One.Z * 255f));
	}

	public virtual void SetTargetColours(float blendTime, Vector3 TargetColour)
	{
		if (blendTime == 0f)
		{
			SetAllColours(TargetColour);
			return;
		}
		fColourTransitionTime = blendTime;
		fTargetRed = TargetColour.X;
		fTargetGreen = TargetColour.Y;
		fTargetBlue = TargetColour.Z;
	}

	public void SetPrimaryColours(float blendTime, Vector3 StartClr)
	{
		fColourTransitionTime = blendTime;
		fRed = StartClr.X;
		fGreen = StartClr.Y;
		fBlue = StartClr.Z;
	}

	public void SetColours(bool TargetColoursOnly, float blendTime, Vector3 StartClr, Vector3 TargetClr)
	{
		SetColours(TargetColoursOnly, blendTime, StartClr.X, StartClr.Y, StartClr.Z, TargetClr.X, TargetClr.Y, TargetClr.Z);
	}

	public virtual void SetColours(bool TargetColoursOnly, float blendTime, float Red, float Green, float Blue, float TargetRed, float TargetGreen, float TargetBlue)
	{
		fColourTransitionTime = blendTime;
		fTargetRed = TargetRed;
		fTargetGreen = TargetGreen;
		fTargetBlue = TargetBlue;
		if (!TargetColoursOnly)
		{
			fRed = Red;
			fGreen = Green;
			fBlue = Blue;
			if (blendTime == 0f)
			{
				fTargetRed = Red;
				fTargetGreen = Green;
				fTargetBlue = Blue;
			}
		}
	}

	public virtual void SetAllColours(Vector3 Clr)
	{
		fTargetRed = Clr.X;
		fTargetGreen = Clr.Y;
		fTargetBlue = Clr.Z;
		fRed = Clr.X;
		fGreen = Clr.Y;
		fBlue = Clr.Z;
	}

	public void SetAllColoursfromBytes(int Red, int Green, int Blue)
	{
		fTargetRed = (float)Red / 255f;
		fTargetGreen = (float)Green / 255f;
		fTargetBlue = (float)Blue / 255f;
		fRed = fTargetRed;
		fGreen = fTargetGreen;
		fBlue = fTargetBlue;
	}

	public void SetAllColours(float Red, float Green, float Blue)
	{
		fTargetRed = Red;
		fTargetGreen = Green;
		fTargetBlue = Blue;
		fRed = fTargetRed;
		fGreen = fTargetGreen;
		fBlue = fTargetBlue;
	}

	public void SetColourDelay(float _ColourDelay)
	{
		ColourDelay = _ColourDelay;
	}

	public virtual void UpdateColours(float DeltaTime)
	{
		if (!(DeltaTime > 0f))
		{
			return;
		}
		if (ColourDelay > 0f)
		{
			ColourDelay -= DeltaTime;
			return;
		}
		if (fRed != fTargetRed || fGreen != fTargetGreen || fBlue != fTargetBlue)
		{
			fRed += (fTargetRed - fRed) / fColourTransitionTime * DeltaTime;
			fGreen += (fTargetGreen - fGreen) / fColourTransitionTime * DeltaTime;
			fBlue += (fTargetBlue - fBlue) / fColourTransitionTime * DeltaTime;
			fColourTransitionTime -= DeltaTime;
			if (fColourTransitionTime < 0f)
			{
				fColourTransitionTime = 0f;
				fRed = fTargetRed;
				fGreen = fTargetGreen;
				fBlue = fTargetBlue;
			}
		}
		if (fAlpha != fTargetAlpha)
		{
			fAlpha += (fTargetAlpha - fAlpha) / fAlphaTransitionTime * DeltaTime;
			fAlphaTransitionTime -= DeltaTime;
			if (fAlphaTransitionTime < 0f)
			{
				fAlphaTransitionTime = 0f;
				fAlpha = fTargetAlpha;
			}
		}
	}

	public void ColourCycle(float TimeLength, float R, float G, float B, float TR, float TG, float TB)
	{
		if (fRed == fTargetRed && fGreen == fTargetGreen && fBlue == fTargetBlue)
		{
			if (fRed == R && fGreen == G && fBlue == B)
			{
				SetColours(TargetColoursOnly: true, TimeLength, 0f, 0f, 0f, TR, TG, TB);
			}
			else
			{
				SetColours(TargetColoursOnly: true, TimeLength, 0f, 0f, 0f, R, G, B);
			}
		}
	}

	public void AlphaCycle(float TimeLength, float Max, float Min)
	{
		if (fAlpha >= Max)
		{
			SetAlpha(AlphaTargetOnly: true, TimeLength, fAlpha, Min);
		}
		else if (fAlpha <= Min)
		{
			SetAlpha(AlphaTargetOnly: true, TimeLength, fAlpha, Max);
		}
		else if (fAlpha == fTargetAlpha)
		{
			if (fTargetAlpha > Max)
			{
				SetAlpha(AlphaTargetOnly: true, TimeLength, fAlpha, Max);
			}
			else
			{
				SetAlpha(AlphaTargetOnly: true, TimeLength, fAlpha, Min);
			}
		}
	}
}
