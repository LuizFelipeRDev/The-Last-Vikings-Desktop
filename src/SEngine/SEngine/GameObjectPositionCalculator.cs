using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

internal class GameObjectPositionCalculator
{
	private Vector2 DrawLocation;

	private float DrawScale;

	private bool IsCulled;

	public GameObjectPositionCalculator()
	{
		IsCulled = false;
	}

	public void UpdateWorldOffsetDrawPositions(GameObject G_object, Vector2 Offset, float AdjustedWOrldScale, bool CheckCull = true)
	{
		IsCulled = false;
		DrawLocation = RenderMath.TranslateWorldSpaceToScreenSpace(G_object.vLocation);
		DrawLocation += CameraShake.CameraShakeOffset;
		DrawLocation += Sengine.ZoomOriginDrawOffset * AdjustedWOrldScale;
		DrawLocation = RenderMath.Reposition(DrawLocation);
		DrawScale = RenderMath.Rescale(G_object.scale * AdjustedWOrldScale);
		if (CheckCull)
		{
			IsCulled = CheckCulling(G_object.DrawOrigin, G_object.DrawRect);
		}
	}

	private bool CheckCulling(Vector2 DrawOrigin, Rectangle DrawRect)
	{
		bool result = true;
		if (DrawLocation.Y + ((float)DrawRect.Height - DrawOrigin.Y) * DrawScale > 0f && DrawLocation.Y - DrawOrigin.Y * DrawScale < Game1.ScreenResolution.Y && DrawLocation.X + ((float)DrawRect.Width - DrawOrigin.X) * DrawScale > 0f && DrawLocation.X - DrawOrigin.X * DrawScale < Game1.ScreenResolution.X)
		{
			result = false;
		}
		return result;
	}

	public void UpdateWorldOffsetDistanceDrawPosition(GameObject g_object, Vector2 Offset, float ZDepth_Inverted, bool XOnly = false, bool YOnly = false, bool CheckCull = true, bool UseZDepthForcale = false)
	{
		IsCulled = false;
		Vector2 vector = Offset + g_object.vLocation - new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		vector *= ZDepth_Inverted;
		DrawLocation = vector + new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		if (XOnly)
		{
			DrawLocation.Y = g_object.vLocation.Y + Offset.Y;
		}
		if (YOnly)
		{
			DrawLocation.X = g_object.vLocation.X + Offset.X;
		}
		DrawLocation = RenderMath.TranslateWorldSpaceToScreenSpace(DrawLocation);
		DrawLocation += CameraShake.CameraShakeOffset;
		DrawLocation += Sengine.ZoomOriginDrawOffset * Sengine.WorldOriginandScale.Z;
		DrawLocation = RenderMath.Reposition(DrawLocation);
		if (UseZDepthForcale)
		{
			DrawScale = RenderMath.Rescale(g_object.scale * Sengine.WorldOriginandScale.Z * ZDepth_Inverted);
		}
		else
		{
			DrawScale = RenderMath.Rescale(g_object.scale * Sengine.WorldOriginandScale.Z);
		}
		if (CheckCull)
		{
			IsCulled = CheckCulling(g_object.DrawOrigin, g_object.DrawRect);
		}
	}

	public void SetPositions(GameObject G_Object, Vector2 Offset, bool CheckCull = true)
	{
		IsCulled = false;
		DrawScale = RenderMath.Rescale(G_Object.scale);
		DrawLocation = RenderMath.Reposition(G_Object.vLocation + Offset);
		if (CheckCull)
		{
			IsCulled = CheckCulling(G_Object.DrawOrigin, G_Object.DrawRect);
		}
	}

	public void PrecalculatedDraw(SpriteBatch spritebatch, Texture2D texture, BObject G_Obj, Rectangle DrawRect)
	{
		if (!IsCulled)
		{
			spritebatch.Draw(texture, DrawLocation, DrawRect, G_Obj.GetColour() * G_Obj.fAlpha, G_Obj.Rotation, G_Obj.DrawOrigin, DrawScale, SpriteEffects.None, 0f);
		}
	}
}
