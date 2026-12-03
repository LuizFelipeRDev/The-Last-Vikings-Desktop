using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.HSVTintSystem;

namespace SEngine;

public class GameObject : BObject
{
	public bool bActive;

	public bool DrawtoRectangle;

	public Rectangle DrawRect;

	private float ZDepth;

	public float ZDepth_Inverted;

	public bool FlipRender;

	public HSVTintObject HSVTintObj;

	private static Vector2 _vLocation = Vector2.Zero;

	public float Z_Depth
	{
		get
		{
			return ZDepth;
		}
		set
		{
			ZDepth = value;
			ZDepth_Inverted = 1f - ZDepth;
		}
	}

	public GameObject()
	{
		DrawtoRectangle = true;
		SetAlpha(AlphaTargetOnly: false, 1f, 1f, 1f);
		SetColours(TargetColoursOnly: false, 1f, 1f, 1f, 1f, 1f, 1f, 1f);
		scale = 1f;
		ZDepth = 0f;
		FlipRender = false;
	}

	public GameObject(GameObject DeepCopyThis)
	{
		bActive = DeepCopyThis.bActive;
		DrawtoRectangle = DeepCopyThis.DrawtoRectangle;
		DrawRect = DeepCopyThis.DrawRect;
		ZDepth = DeepCopyThis.ZDepth;
		ZDepth_Inverted = DeepCopyThis.ZDepth_Inverted;
		FlipRender = DeepCopyThis.FlipRender;
		DeepCopy(DeepCopyThis);
	}

	public static Vector2 GetDrawOriginFromRectangle(DrawOriginPosition draworiginposition, Rectangle DrawRect)
	{
		return draworiginposition switch
		{
			DrawOriginPosition.BottomLeft => new Vector2(0f, DrawRect.Height), 
			DrawOriginPosition.BottomRight => new Vector2(DrawRect.Width, DrawRect.Height), 
			DrawOriginPosition.TopLeft => new Vector2(0f, 0f), 
			DrawOriginPosition.TopRight => new Vector2(DrawRect.Width, 0f), 
			DrawOriginPosition.CenterRight => new Vector2(DrawRect.Width, (float)DrawRect.Height * 0.5f), 
			DrawOriginPosition.CentreLeft => new Vector2(0f, (float)DrawRect.Height * 0.5f), 
			DrawOriginPosition.CentreBottom => new Vector2((float)DrawRect.Width * 0.5f, DrawRect.Height), 
			DrawOriginPosition.CentreTop => new Vector2((float)DrawRect.Width * 0.5f, 0f), 
			DrawOriginPosition.Centre => new Vector2((float)DrawRect.Width * 0.5f, (float)DrawRect.Height * 0.5f), 
			_ => Vector2.Zero, 
		};
	}

	public Vector3 GetColourAsVector3()
	{
		return new Vector3(fRed, fGreen, fBlue);
	}

	public void CloneColours(GameObject CopyThisGameObject)
	{
		fRed = CopyThisGameObject.fRed;
		fGreen = CopyThisGameObject.fGreen;
		fBlue = CopyThisGameObject.fBlue;
		fTargetRed = CopyThisGameObject.fTargetRed;
		fTargetBlue = CopyThisGameObject.fTargetBlue;
		fTargetGreen = CopyThisGameObject.fTargetGreen;
		fAlpha = CopyThisGameObject.fAlpha;
		fTargetAlpha = CopyThisGameObject.fTargetAlpha;
		fAlphaTransitionTime = CopyThisGameObject.fAlphaTransitionTime;
		fColourTransitionTime = CopyThisGameObject.fColourTransitionTime;
	}

	public static int CompareForSort(GameObject ObjectA, GameObject ObjectB)
	{
		if (ObjectA.ZDepth < ObjectB.ZDepth)
		{
			return 1;
		}
		if (ObjectA.ZDepth > ObjectB.ZDepth)
		{
			return -1;
		}
		return 0;
	}

	public void SetZDepth(float Z_Distance)
	{
		ZDepth = Z_Distance;
		ZDepth_Inverted = 1f - ZDepth;
	}

	public float GetZDepth()
	{
		return ZDepth;
	}

	public virtual void DrawCustomColourNonUniformRectangle(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, Color Clr, float Alpha, float DrawRotation, Rectangle rectan, Vector2 ThisDrawOrigin)
	{
		spritebatch.Draw(SpriteToDraw, Location, rectan, Clr * Alpha, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
	}

	public virtual void DrawCustomColourNonUniform(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, Color Clr, float Alpha, float DrawRotation, bool DrawToRect)
	{
		Location = RenderMath.Reposition(Location);
		Scale = RenderMath.Reposition(Scale);
		if (!DrawToRect)
		{
			spritebatch.Draw(SpriteToDraw, Location, null, Clr * Alpha, DrawRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
		}
		else
		{
			spritebatch.Draw(SpriteToDraw, Location, DrawRect, Clr * Alpha, DrawRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
		}
	}

	public virtual void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Offset)
	{
		Draw(spritebatch, SpriteToDraw, vLocation + Offset, scale, Rotation, DrawtoRectangle);
	}

	public virtual void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Offset, float Alpha)
	{
		Draw(spritebatch, SpriteToDraw, vLocation + Offset, scale, Rotation, DrawInToRectangle: true, DrawRect, Alpha, GetColour(), DrawOrigin);
	}

	public virtual void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Offset, Vector2 VectorScale)
	{
		Draw(spritebatch, SpriteToDraw, vLocation + Offset, VectorScale, Rotation, DrawRect, fAlpha, GetColour());
	}

	public virtual void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Offset, Vector2 VectorScale, float Alpha)
	{
		Draw(spritebatch, SpriteToDraw, vLocation + Offset, VectorScale, Rotation, DrawRect, Alpha, GetColour());
	}

	public virtual void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw)
	{
		Draw(spritebatch, SpriteToDraw, vLocation, scale, Rotation, DrawtoRectangle);
	}

	public void SetDrawOriginToCentre()
	{
		DrawOrigin = new Vector2((float)DrawRect.Width * 0.5f, (float)DrawRect.Height * 0.5f);
	}

	public void SetDrawOriginToPoint(DrawOriginPosition draworiginposition)
	{
		DrawOrigin = GetDrawOriginFromRectangle(draworiginposition, DrawRect);
	}

	public void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Offset, float Scale, float _Alpha)
	{
		Draw(spritebatch, SpriteToDraw, Offset + vLocation, Scale, Rotation, DrawtoRectangle, DrawRect, _Alpha, GetColour());
	}

	public void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, float Scale, float DrawRotation, bool DrawInToRectangle)
	{
		Color colour = GetColour();
		Draw(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawInToRectangle, DrawRect, fAlpha, colour);
	}

	public void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, float Scale, float DrawRotation, bool DrawInToRectangle, Rectangle DrawThisRectangle, float Alpha, Color MyColour)
	{
		Draw(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawInToRectangle, DrawThisRectangle, Alpha, MyColour, DrawOrigin);
	}

	public void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, float Scale, float DrawRotation, bool DrawInToRectangle, Rectangle DrawThisRectangle, float Alpha, Color MyColour, Vector2 ThisDrawOrigin)
	{
		if (!(Alpha > 0f))
		{
			return;
		}
		Location = RenderMath.Reposition(Location);
		Scale = RenderMath.Rescale(Scale);
		if (!DrawInToRectangle)
		{
			if (HSVTintObj == null)
			{
				spritebatch.Draw(SpriteToDraw, Location, null, MyColour * Alpha, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
				return;
			}
			HSVTintObj.EmbedAlphaIntoColor(Alpha);
			spritebatch.Draw(SpriteToDraw, Location, null, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
			return;
		}
		Vector2 vector = new Vector2(0.76f, 0.78f);
		if (HSVTintObj == null)
		{
			if (FlipRender)
			{
				spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.FlipHorizontally, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
			}
		}
		else
		{
			HSVTintObj.EmbedAlphaIntoColor(Alpha);
			spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
		}
	}

	public virtual void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, float DrawRotation, Rectangle DrawThisRectangle, float Alpha, Color MyColour)
	{
		Draw(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawInToRectangle: true, DrawThisRectangle, Alpha, MyColour, DrawOrigin);
	}

	public void Draw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, float DrawRotation, bool DrawInToRectangle, Rectangle DrawThisRectangle, float Alpha, Color MyColour, Vector2 ThisDrawOrigin)
	{
		if (Alpha > 0f)
		{
			Location = RenderMath.Reposition(Location);
			Scale = RenderMath.Reposition(Scale);
			Scale -= Flags.ScreenOffset;
			if (!DrawInToRectangle)
			{
				spritebatch.Draw(SpriteToDraw, Location, null, MyColour * Alpha, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, ThisDrawOrigin, Scale, SpriteEffects.None, 0f);
			}
		}
	}

	public virtual void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw)
	{
		WorldOffsetDraw(spritebatch, SpriteToDraw, vLocation, scale, Rotation);
	}

	public virtual void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, float Scale, float DrawRotation)
	{
		Color colour = GetColour();
		WorldOffsetDraw(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawRect, fAlpha, colour);
	}

	public virtual void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, float DrawRotation)
	{
		Color colour = GetColour();
		WorldOffsetDraw(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawRect, fAlpha, colour, 0f, ScaleVector: true);
	}

	public void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, float Alpha)
	{
		Color colour = GetColour();
		WorldOffsetDraw(spritebatch, SpriteToDraw, vLocation, scale, Rotation, DrawRect, Alpha, colour);
	}

	public void WorldOffsetDrawCustomWorldScale(Vector2 Location, float NewWorldScale, float Scale, SpriteBatch spritebatch, Texture2D SpriteToDraw)
	{
		WorldOffsetDrawCustomWorldScale(Location, NewWorldScale, Scale, spritebatch, SpriteToDraw, DrawCustomVectorScale: false, Vector2.Zero);
	}

	public void WorldOffsetDrawCustomWorldScale(Vector2 Location, float NewWorldScale, float Scale, SpriteBatch spritebatch, Texture2D SpriteToDraw, bool DrawCustomVectorScale, Vector2 CustomVectorScale)
	{
		WorldOffsetDrawCustomWorldScale(Location, NewWorldScale, Scale, spritebatch, SpriteToDraw, DrawCustomVectorScale, CustomVectorScale, Rotation);
	}

	public void WorldOffsetDrawCustomWorldScale(Vector2 Location, float NewWorldScale, float Scale, SpriteBatch spritebatch, Texture2D SpriteToDraw, bool DrawCustomVectorScale, Vector2 CustomVectorScale, float ThisRotation)
	{
		Location = RenderMath.TranslateWorldSpaceCustomeScaleToScreenSpace(Location, NewWorldScale);
		Location = RenderMath.Reposition(Location);
		if (!DrawCustomVectorScale)
		{
			Scale = RenderMath.Rescale(Scale);
			if (!DrawtoRectangle)
			{
				spritebatch.Draw(SpriteToDraw, Location, null, GetColour() * fAlpha, ThisRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, Location, DrawRect, GetColour() * fAlpha, ThisRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
			}
		}
		else if (!DrawtoRectangle)
		{
			spritebatch.Draw(SpriteToDraw, Location, null, GetColour() * fAlpha, ThisRotation, DrawOrigin, RenderMath.Reposition(CustomVectorScale), SpriteEffects.None, 0f);
		}
		else
		{
			spritebatch.Draw(SpriteToDraw, Location, DrawRect, GetColour() * fAlpha, ThisRotation, DrawOrigin, RenderMath.Reposition(CustomVectorScale), SpriteEffects.None, 0f);
		}
	}

	public void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, float Scale, float DrawRotation, Rectangle DrawThisRectangle, float Alpha, Color MyColour, bool DoNotDrawIfNotOnScreen = false)
	{
		if (!FlipRender)
		{
			WorldOffsetDraw(spritebatch, SpriteToDraw, Location, Vector2.Zero, DrawRotation, DrawThisRectangle, Alpha, MyColour, Scale, ScaleVector: false, DoNotDrawIfNotOnScreen);
		}
		else
		{
			WorldOffsetDrawFlip(spritebatch, SpriteToDraw, Location, Vector2.Zero, DrawRotation, DrawThisRectangle, Alpha, MyColour, Scale, ScaleVector: false, DoNotDrawIfNotOnScreen);
		}
	}

	public void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, float DrawRotation, bool DrawInToRectangle, Rectangle DrawThisRectangle, float Alpha, Color MyColour)
	{
		if (!FlipRender)
		{
			WorldOffsetDraw(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawThisRectangle, Alpha, MyColour, 0f, ScaleVector: true);
		}
		else
		{
			WorldOffsetDrawFlip(spritebatch, SpriteToDraw, Location, Scale, DrawRotation, DrawThisRectangle, Alpha, MyColour, 0f, ScaleVector: true);
		}
	}

	public void WorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, float DrawRotation, Rectangle DrawThisRectangle, float Alpha, Color MyColour, float fScale, bool ScaleVector, bool DoNotDrawIfNotOnScreen = false)
	{
		if (!(Alpha > 0f))
		{
			return;
		}
		Location = RenderMath.TranslateWorldSpaceToScreenSpace(Location);
		Location += CameraShake.CameraShakeOffset;
		Location = RenderMath.Reposition(Location);
		fScale = RenderMath.Rescale(fScale * Sengine.WorldOriginandScale.Z);
		if (ScaleVector)
		{
			Scale.X = RenderMath.Rescale(Scale.X * Sengine.WorldOriginandScale.Z);
			Scale.Y = RenderMath.Rescale(Scale.Y * Sengine.WorldOriginandScale.Z);
		}
		bool flag = true;
		if (DoNotDrawIfNotOnScreen)
		{
			if (vLocation.X + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.X - (float)DrawRect.Width * fScale > Game1.ScreenResolution.X)
			{
				flag = false;
			}
			if (vLocation.Y + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.Y - (float)DrawRect.Width * fScale > Game1.ScreenResolution.Y)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		if (!DrawtoRectangle)
		{
			if (ScaleVector)
			{
				spritebatch.Draw(SpriteToDraw, Location, null, MyColour * Alpha, DrawRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, Location, null, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
			}
		}
		else if (ScaleVector)
		{
			if (HSVTintObj == null)
			{
				spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
				return;
			}
			HSVTintObj.HSVMinMaxIndexColor.A = (byte)(Alpha * 255f);
			spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, DrawOrigin, Scale, SpriteEffects.None, 0f);
		}
		else if (HSVTintObj == null)
		{
			spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
		}
		else
		{
			HSVTintObj.EmbedAlphaIntoColor(Alpha);
			spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
		}
	}

	public void WorldOffsetDrawFlip(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, Vector2 Scale, float DrawRotation, Rectangle DrawThisRectangle, float Alpha, Color MyColour, float fScale, bool ScaleVector, bool DoNotDrawIfNotOnScreen = false)
	{
		if (!(Alpha > 0f))
		{
			return;
		}
		Location = RenderMath.TranslateWorldSpaceToScreenSpace(Location);
		Location += CameraShake.CameraShakeOffset;
		Location = RenderMath.Reposition(Location);
		fScale = RenderMath.Rescale(fScale * Sengine.WorldOriginandScale.Z);
		if (ScaleVector)
		{
			Scale.X = RenderMath.Rescale(Scale.X * Sengine.WorldOriginandScale.Z);
			Scale.Y = RenderMath.Rescale(Scale.Y * Sengine.WorldOriginandScale.Z);
		}
		bool flag = true;
		if (DoNotDrawIfNotOnScreen)
		{
			if (vLocation.X + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.X - (float)DrawRect.Width * fScale > Game1.ScreenResolution.X)
			{
				flag = false;
			}
			if (vLocation.Y + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.Y - (float)DrawRect.Width * fScale > Game1.ScreenResolution.Y)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		if (!DrawtoRectangle)
		{
			if (ScaleVector)
			{
				spritebatch.Draw(SpriteToDraw, Location, null, MyColour * Alpha, DrawRotation, DrawOrigin, Scale, SpriteEffects.FlipHorizontally, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, Location, null, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.FlipHorizontally, 0f);
			}
		}
		else if (ScaleVector)
		{
			spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, Scale, SpriteEffects.FlipHorizontally, 0f);
		}
		else
		{
			spritebatch.Draw(SpriteToDraw, Location, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.FlipHorizontally, 0f);
		}
	}

	public void WorldOffsetDistanceDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, bool CheckCull, bool UseZDepthForScale = false, bool XOnly = false, bool YOnly = false, float ScaleMultiplier = 1f, float OffsetInWorldSpaceX = 0f, float OffsetInWorldSpaceY = 0f)
	{
		WorldOffsetDistanceDraw(spritebatch, SpriteToDraw, UseVectorScale: false, Vector2.Zero, CheckCull, UseZDepthForScale, XOnly, YOnly, ScaleMultiplier, OffsetInWorldSpaceX, OffsetInWorldSpaceY);
	}

	public void WorldOffsetDistanceDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, bool UseVectorScale, Vector2 VScale, bool CheckCull, bool UseZDepthForScale = false, bool XOnly = false, bool YOnly = false, float ScaleMultiplier = 1f, float OffsetInWorldSpaceX = 0f, float OffsetInWorldSpaceY = 0f)
	{
		WorldOffsetDistanceDraw(spritebatch, SpriteToDraw, UseVectorScale, VScale, CheckCull, vLocation, UseZDepthForScale, XOnly, YOnly, ScaleMultiplier, OffsetInWorldSpaceX, OffsetInWorldSpaceY);
	}

	public void WorldOffsetDistanceDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, bool UseVectorScale, Vector2 VScale, bool CheckCull, Vector2 _Location, bool UseZDepthForScale = false, bool XOnly = false, bool YOnly = false, float ScaleMultiplier = 1f, float OffsetInWorldSpaceX = 0f, float OffsetInWorldSpaceY = 0f)
	{
		Vector2 position = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(_Location, ZDepth_Inverted, XOnly, YOnly, OffsetInWorldSpaceX, OffsetInWorldSpaceY);
		position += CameraShake.CameraShakeOffset;
		position = RenderMath.Reposition(position);
		float num = 1f;
		if (UseZDepthForScale)
		{
			num = RenderMath.Rescale(scale * Sengine.WorldOriginandScale.Z * ZDepth_Inverted);
		}
		else if (UseVectorScale)
		{
			VScale = RenderMath.Reposition(VScale * Sengine.WorldOriginandScale.Z);
		}
		else
		{
			num = RenderMath.Rescale(scale * Sengine.WorldOriginandScale.Z);
		}
		bool flag = false;
		if (CheckCull)
		{
			if (position.X + (float)DrawRect.Width * num < 0f)
			{
				flag = true;
			}
			else if (position.X - (float)DrawRect.Width * num > Game1.ScreenResolution.X)
			{
				flag = true;
			}
			else if (position.Y + (float)DrawRect.Height * num < 0f)
			{
				flag = true;
			}
			else if (position.Y - (float)DrawRect.Height * num > Game1.ScreenResolution.Y)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		if (UseVectorScale)
		{
			if (HSVTintObj == null)
			{
				spritebatch.Draw(SpriteToDraw, position, DrawRect, GetColour() * fAlpha, Rotation, DrawOrigin, VScale * ScaleMultiplier, SpriteEffects.None, 0f);
				return;
			}
			HSVTintObj.EmbedAlphaIntoColor(fAlpha);
			spritebatch.Draw(SpriteToDraw, position, DrawRect, HSVTintObj.HSVMinMaxIndexColor, Rotation, DrawOrigin, VScale * ScaleMultiplier, SpriteEffects.None, 0f);
		}
		else if (HSVTintObj == null)
		{
			spritebatch.Draw(SpriteToDraw, position, DrawRect, GetColour() * fAlpha, Rotation, DrawOrigin, num * ScaleMultiplier, SpriteEffects.None, 0f);
		}
		else
		{
			HSVTintObj.EmbedAlphaIntoColor(fAlpha);
			spritebatch.Draw(SpriteToDraw, position, DrawRect, HSVTintObj.HSVMinMaxIndexColor, Rotation, DrawOrigin, num * ScaleMultiplier, SpriteEffects.None, 0f);
		}
	}

	public virtual void WorldOffsetDistanceDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, Vector2 Location, bool XOnly = true, bool YOnly = false)
	{
		Color colour = GetColour();
		WorldOffsetDistanceDraw(spritebatch, SpriteToDraw, UseVectorScale: false, Vector2.Zero, CheckCull: false, Location, UseZDepthForScale: false, XOnly, YOnly);
	}

	public void WorldOffsetFullScreenTileDrawObject(SpriteBatch spritebatch, Texture2D SpriteToDraw, bool DistanceDraw = false, bool XOnly = false, bool YOnly = false)
	{
		Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
		vector += CameraShake.CameraShakeOffset;
		float num = (float)DrawRect.Height * scale * Sengine.WorldOriginandScale.Z;
		if (vector.Y > 0f)
		{
			while (vector.Y > 0f)
			{
				vLocation.Y -= num;
				vector.Y -= (float)DrawRect.Height * scale;
			}
		}
		else if (vector.Y < 0f - num)
		{
			while (vector.Y < 0f - num)
			{
				vLocation.Y += num;
				vector.Y += (float)DrawRect.Height * scale;
			}
		}
		float y = vLocation.Y;
		while (vector.Y < Sengine.ReferenceScreenRes.Y)
		{
			WorldOffsetTileDrawObject(spritebatch, SpriteToDraw);
			vLocation.Y += (float)DrawRect.Height * scale;
			vector.Y += num;
		}
		vLocation.Y = y;
	}

	public void WorldOffsetTileDrawObject(SpriteBatch spritebatch, Texture2D SpriteToDraw, bool DistanceDraw = false, bool XOnly = false, bool YOnly = false)
	{
		float x = Sengine.ReferenceScreenRes.X;
		if (DrawOrigin.X != 0f)
		{
			x += (float)DrawRect.Width * scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		Vector2 zero = Vector2.Zero;
		if (DistanceDraw || ZDepth != 0f)
		{
			zero = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this, XOnly, YOnly);
			zero += CameraShake.CameraShakeOffset;
			zero = RenderMath.Reposition(zero);
		}
		else
		{
			zero = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			zero += CameraShake.CameraShakeOffset;
			zero = RenderMath.Reposition(zero);
		}
		float num = RenderMath.Rescale(scale * Sengine.WorldOriginandScale.Z);
		int num2 = (int)(Math.Abs(Game1.ScreenResolution.X) / (num * (float)DrawRect.Width));
		if (zero.X > 0f)
		{
			while (zero.X > 0f)
			{
				zero.X -= num * (float)DrawRect.Width;
			}
		}
		else if (zero.X < 0f - num * (float)DrawRect.Width)
		{
			while (zero.X < 0f - num * (float)DrawRect.Width)
			{
				zero.X += num * (float)DrawRect.Width;
			}
		}
		float num3 = num * (float)DrawRect.Width;
		float num4 = 1f;
		if (DrawOrigin.X != 0f)
		{
			num4 += DrawOrigin.X * num;
			num4 *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		while (zero.X < Game1.ScreenResolution.X + num3 + num4)
		{
			spritebatch.Draw(SpriteToDraw, zero, DrawRect, GetColour() * fAlpha, Rotation, DrawOrigin, num, SpriteEffects.None, 0f);
			zero.X += num3;
		}
	}

	public void TileDrawObject(SpriteBatch spritebatch, Texture2D SpriteToDraw, float _scaleMultiplier = 1f)
	{
		Vector2 position = vLocation;
		if (fAlpha > 0f)
		{
			while (position.X < Sengine.ReferenceScreenRes.X)
			{
				float num = RenderMath.Rescale(scale);
				Vector2 position2 = RenderMath.Reposition(position);
				spritebatch.Draw(SpriteToDraw, position2, DrawRect, GetColour() * fAlpha, Rotation, DrawOrigin, num * _scaleMultiplier, SpriteEffects.None, 0f);
				position.X += (float)DrawRect.Width * scale;
			}
		}
	}

	public void QuickWorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, ref Vector2 Location, ref Vector2 VScals, float DrawRotation, ref Rectangle DrawThisRectangle, float Alpha, ref Color MyColour, float fScale, bool ScaleVector, ref Vector2 ThreadVectorLoc, ref Vector2 ThreadVectorScale, bool DoNotDrawIfNotOnScreen = false)
	{
		ThreadVectorLoc.X = Location.X;
		ThreadVectorLoc.Y = Location.Y;
		ThreadVectorScale.X = VScals.X;
		ThreadVectorScale.Y = VScals.Y;
		if (FlipRender)
		{
			ThreadVectorScale.X *= -1f;
		}
		if (!(Alpha > 0f))
		{
			return;
		}
		RenderMath.QuickTranslateWorldSpaceToScreenSpace(ref ThreadVectorLoc);
		ThreadVectorLoc += CameraShake.CameraShakeOffset;
		RenderMath.QuickReposition(ref ThreadVectorLoc);
		fScale = RenderMath.Rescale(fScale * Sengine.WorldOriginandScale.Z);
		if (ScaleVector)
		{
			ThreadVectorScale.X = RenderMath.Rescale(ThreadVectorScale.X * Sengine.WorldOriginandScale.Z);
			ThreadVectorScale.Y = RenderMath.Rescale(ThreadVectorScale.Y * Sengine.WorldOriginandScale.Z);
		}
		bool flag = true;
		if (DoNotDrawIfNotOnScreen)
		{
			if (vLocation.X + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.X - (float)DrawRect.Width * fScale > Game1.ScreenResolution.X)
			{
				flag = false;
			}
			if (vLocation.Y + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.Y - (float)DrawRect.Width * fScale > Game1.ScreenResolution.Y)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		if (!DrawtoRectangle)
		{
			if (ScaleVector)
			{
				spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, null, MyColour * Alpha, DrawRotation, DrawOrigin, ThreadVectorScale, SpriteEffects.None, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, null, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
			}
		}
		else if (ScaleVector)
		{
			if (HSVTintObj == null)
			{
				spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, ThreadVectorScale, SpriteEffects.None, 0f);
				return;
			}
			HSVTintObj.HSVMinMaxIndexColor.A = (byte)(Alpha * 255f);
			spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, DrawOrigin, ThreadVectorScale, SpriteEffects.None, 0f);
		}
		else if (HSVTintObj == null)
		{
			spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
		}
		else
		{
			HSVTintObj.HSVMinMaxIndexColor.A = (byte)(Alpha * 255f);
			spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
		}
	}

	public void QuickWorldOffsetDraw(SpriteBatch spritebatch, Texture2D SpriteToDraw, ref Vector2 Location, ref Vector2 VScals, float DrawRotation, Rectangle DrawThisRectangle, float Alpha, Color MyColour, float fScale, bool ScaleVector, ref Vector2 ThreadVectorLoc, ref Vector2 ThreadVectorScale, bool DoNotDrawIfNotOnScreen = false)
	{
		ThreadVectorLoc.X = Location.X;
		ThreadVectorLoc.Y = Location.Y;
		ThreadVectorScale.X = VScals.X;
		ThreadVectorScale.Y = VScals.Y;
		if (FlipRender)
		{
			ThreadVectorScale.X *= -1f;
			ScaleVector = true;
		}
		if (!(Alpha > 0f))
		{
			return;
		}
		RenderMath.QuickTranslateWorldSpaceToScreenSpace(ref ThreadVectorLoc);
		ThreadVectorLoc += CameraShake.CameraShakeOffset;
		RenderMath.QuickReposition(ref ThreadVectorLoc);
		fScale = RenderMath.Rescale(fScale * Sengine.WorldOriginandScale.Z);
		if (ScaleVector)
		{
			ThreadVectorScale.X = RenderMath.Rescale(ThreadVectorScale.X * Sengine.WorldOriginandScale.Z);
			ThreadVectorScale.Y = RenderMath.Rescale(ThreadVectorScale.Y * Sengine.WorldOriginandScale.Z);
		}
		bool flag = true;
		if (DoNotDrawIfNotOnScreen)
		{
			if (vLocation.X + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.X - (float)DrawRect.Width * fScale > Game1.ScreenResolution.X)
			{
				flag = false;
			}
			if (vLocation.Y + (float)DrawRect.Width * fScale < 0f)
			{
				flag = false;
			}
			else if (vLocation.Y - (float)DrawRect.Width * fScale > Game1.ScreenResolution.Y)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		if (!DrawtoRectangle)
		{
			if (ScaleVector)
			{
				spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, null, MyColour * Alpha, DrawRotation, DrawOrigin, ThreadVectorScale, SpriteEffects.None, 0f);
			}
			else
			{
				spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, null, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
			}
		}
		else if (ScaleVector)
		{
			if (HSVTintObj == null)
			{
				spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, ThreadVectorScale, SpriteEffects.None, 0f);
				return;
			}
			HSVTintObj.HSVMinMaxIndexColor.A = (byte)(Alpha * 255f);
			spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, DrawOrigin, ThreadVectorScale, SpriteEffects.None, 0f);
		}
		else if (HSVTintObj == null)
		{
			spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, MyColour * Alpha, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
		}
		else
		{
			HSVTintObj.HSVMinMaxIndexColor.A = (byte)(Alpha * 255f);
			spritebatch.Draw(SpriteToDraw, ThreadVectorLoc, DrawThisRectangle, HSVTintObj.HSVMinMaxIndexColor, DrawRotation, DrawOrigin, fScale, SpriteEffects.None, 0f);
		}
	}
}
