using System;
using Microsoft.Xna.Framework;
using SEngine.Rendering;

namespace SEngine;

public class RenderMath
{
	private static Vector2 WorkingVector;

	private static float SixteenNine = 1.7777778f;

	private static Vector2 ThisRePosition;

	private static float RefXMult = 0.0009765625f;

	private static float RefYMult = 0.0013020834f;

	public static Vector2 tempVector = Vector2.Zero;

	public static void SetUpScreenRatio()
	{
		OrientationMath.CalculatAspectRatios(Game1.ScreenResolution);
		Sengine.UltraWideSreenUpwardsMultiplier = 1f;
		Sengine.UltraWideSreenDownardsMultiplier = 1f;
		float num = Game1.ScreenResolution.X / Game1.ScreenResolution.Y;
		float num2 = Game1.ScreenResolution.Y / Game1.ScreenResolution.X;
		float num3 = Sengine.ReferenceScreenRes.X / Sengine.ReferenceScreenRes.Y;
		float num4 = Sengine.ReferenceScreenRes.Y / Sengine.ReferenceScreenRes.X;
		if (num3 < num)
		{
			float num5 = num3;
			float num6 = num;
			Sengine.ScreenRatioUpwardsMultiplier.Y = num6 / num5;
			Sengine.ScreenRationReductionMultiplier.Y = num5 / num6;
			Sengine.ScreenRatioUpwardsMultiplier.X = 1f;
			Sengine.ScreenRationReductionMultiplier.X = 1f;
		}
		else
		{
			float num7 = num4;
			float num8 = num2;
			Sengine.ScreenRatioUpwardsMultiplier.Y = num8 / num7;
			Sengine.ScreenRationReductionMultiplier.Y = num7 / num8;
			Sengine.ScreenRatioUpwardsMultiplier.X = 1f;
			Sengine.ScreenRationReductionMultiplier.X = 1f;
		}
		if (Orientation.IsLandscape)
		{
			Sengine.DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant = 1f;
			Sengine.UltraWideSreenUpwardsMultiplier = 1f;
			Sengine.UltraWideSreenDownardsMultiplier = 1f;
			if (num > SixteenNine)
			{
				float num9 = num;
				Sengine.UltraWideSreenUpwardsMultiplier = num9 / SixteenNine;
				Sengine.UltraWideSreenDownardsMultiplier = SixteenNine / num9;
			}
			return;
		}
		float num10 = num4;
		float num11 = num;
		Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant = num11 / num10;
		Sengine.DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant = num10 / num11;
		float num12 = num3;
		if (num4 > num)
		{
			float num13 = num;
			Sengine.Portrait_ScreenRationReductionMultiplier.Y = num13 / num12;
			Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y = num12 / num13;
			Sengine.Portrait_ScreenRationReductionMultiplier.X = 1f;
			Sengine.Portrait_ScreenRatioUpwardsMultiplier.X = 1f;
		}
		else
		{
			float num14 = num2;
			Sengine.Portrait_ScreenRationReductionMultiplier.Y = num14 / num12;
			Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y = num12 / num14;
			Sengine.Portrait_ScreenRationReductionMultiplier.X = 1f;
			Sengine.Portrait_ScreenRatioUpwardsMultiplier.X = 1f;
		}
		if (num2 > SixteenNine)
		{
			Sengine.UltraWideSreenUpwardsMultiplier = 1f + (num2 - SixteenNine);
			Sengine.UltraWideSreenDownardsMultiplier = 1f + (SixteenNine - num2);
		}
	}

	public static float GetPixelSizeBestMatch(float TargetClamp)
	{
		float num = 1024f / Game1.ScreenResolution.X;
		float num2 = Game1.ScreenResolution.X / 1024f;
		num2 = (float)Math.Round(num2 * TargetClamp);
		if (num2 == 0f)
		{
			num2 += 1f;
		}
		return num2 * num;
	}

	public static float GetPixelZoomOneToOne()
	{
		return 1024f / Game1.ScreenResolution.X;
	}

	public static float GetNearestPerfectPixelZoom(float CurrentZoom, bool ForceRoundUp = false, bool ForceRoundDown = false)
	{
		float num = 1024f / Game1.ScreenResolution.X;
		float num2 = num;
		float num3 = num2;
		if (CurrentZoom > num3)
		{
			if (!ForceRoundDown && !ForceRoundUp)
			{
				while (num3 < CurrentZoom)
				{
					float value = CurrentZoom - num3;
					if (Math.Abs(value) < Math.Abs(CurrentZoom - num3 * 2f))
					{
						return num3;
					}
					num3 *= 2f;
				}
				return num3;
			}
			if (ForceRoundUp)
			{
				while (num3 < CurrentZoom)
				{
					num3 *= 2f;
				}
				return num3;
			}
			if (ForceRoundDown)
			{
				while (num3 < CurrentZoom)
				{
					num3 *= 2f;
				}
				return num3 * 0.5f;
			}
			return CurrentZoom;
		}
		if (CurrentZoom == 0f)
		{
			return num;
		}
		return CurrentZoom;
	}

	public static Vector2 Reposition(Vector2 Position)
	{
		Position.X = Position.X * RefXMult * Game1.ScreenResolution.X + Flags.ScreenOffset.X;
		Position.Y = Position.Y * RefYMult * Game1.ScreenResolution.Y + Flags.ScreenOffset.Y;
		return Position;
	}

	public static void QuickReposition(ref Vector2 Position)
	{
		Position.X = Position.X * RefXMult * Game1.ScreenResolution.X + Flags.ScreenOffset.X;
		Position.Y = Position.Y * RefYMult * Game1.ScreenResolution.Y + Flags.ScreenOffset.Y;
	}

	public static Vector2 Reposition(Vector2 Position, Vector2 Origin, Vector2 scale)
	{
		if (Origin.X == 0f && Origin.Y == 0f)
		{
			ThisRePosition.X = Position.X - Origin.X * scale.X * 0.5f;
			ThisRePosition.Y = Position.Y - Origin.Y * scale.Y * 0.5f;
			ThisRePosition.X = ThisRePosition.X * RefXMult * Game1.ScreenResolution.X;
			ThisRePosition.Y = ThisRePosition.Y * RefYMult * Game1.ScreenResolution.Y;
			ThisRePosition.X += Flags.ScreenOffset.X;
			ThisRePosition.Y += Flags.ScreenOffset.Y;
			return ThisRePosition;
		}
		Position.X = Position.X * RefXMult * Game1.ScreenResolution.X + Flags.ScreenOffset.X;
		Position.Y = Position.Y * RefYMult * Game1.ScreenResolution.Y + Flags.ScreenOffset.Y;
		return Position;
	}

	public static float Rescale(float scale)
	{
		scale = scale * RefXMult * Game1.ScreenResolution.X;
		return scale;
	}

	public static float GetThisObjectWidthAsZDepth(float ObjectScaleTimesRectWidth, float ZDepth)
	{
		if (ZDepth != 1f)
		{
			return ObjectScaleTimesRectWidth / (1f - ZDepth);
		}
		return 1000000f;
	}

	public static Vector2 TranslateWorldSpaceToScreenSpace(Vector2 Location)
	{
		Location.X = Location.X - Sengine.WorldOriginandScale.X + Sengine.HalfReferenceScreenRes.X;
		Location.Y = Location.Y - Sengine.WorldOriginandScale.Y + Sengine.HalfReferenceScreenRes.Y;
		Location.X = Sengine.ZoomOrigin.X + (Location.X - Sengine.ZoomOrigin.X) * Sengine.WorldOriginandScale.Z;
		Location.Y = Sengine.ZoomOrigin.Y + (Location.Y - Sengine.ZoomOrigin.Y) * Sengine.WorldOriginandScale.Z;
		return Location;
	}

	public static void QuickTranslateWorldSpaceToScreenSpace(ref Vector2 Location)
	{
		Location.X = Location.X - Sengine.WorldOriginandScale.X + Sengine.HalfReferenceScreenRes.X;
		Location.Y = Location.Y - Sengine.WorldOriginandScale.Y + Sengine.HalfReferenceScreenRes.Y;
		Location.X = Sengine.ZoomOrigin.X + (Location.X - Sengine.ZoomOrigin.X) * Sengine.WorldOriginandScale.Z;
		Location.Y = Sengine.ZoomOrigin.Y + (Location.Y - Sengine.ZoomOrigin.Y) * Sengine.WorldOriginandScale.Z;
	}

	public static Vector2 TranslateWorldSpaceCustomeScaleToScreenSpace(Vector2 Location, float Wscale)
	{
		Location -= new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		Location += Sengine.ReferenceScreenRes * 0.5f;
		Location = Sengine.ZoomOrigin + (Location - Sengine.ZoomOrigin) * Wscale;
		return Location;
	}

	public static Vector2 GetScreenSizeInWorldSpaceAtSpecificDepth(float ZDepthInverted)
	{
		Vector2 vector = new Vector2(Sengine.ReferenceScreenRes.X, Sengine.ReferenceScreenRes.Y);
		return vector * (Sengine.WorldOriginandScale.Z / ZDepthInverted);
	}

	public static bool CheckGameObjectOnScreenWInWorldSpaceWithDepth(GameObject gameobjectToCheck, bool CheckX = true, bool CheckY = true, bool UsesZdepthForScale_HASNOTBEENCODED = false)
	{
		bool flag = false;
		bool flag2 = false;
		Vector2 vector = TranslateScreenSpaceToWorldOffsetDistanceSpace(gameobjectToCheck.vLocation, gameobjectToCheck.GetZDepth());
		if (CheckX && vector.X - ((float)gameobjectToCheck.DrawRect.Width - ((float)gameobjectToCheck.DrawRect.Width - gameobjectToCheck.DrawOrigin.X)) * gameobjectToCheck.scale * Sengine.ScreenRatioUpwardsMultiplier.Y < Sengine.ReferenceScreenRes.X && vector.X + ((float)gameobjectToCheck.DrawRect.Width - gameobjectToCheck.DrawOrigin.X) * gameobjectToCheck.scale * Sengine.ScreenRatioUpwardsMultiplier.Y > 0f)
		{
			flag = true;
		}
		if (CheckY && vector.Y - ((float)gameobjectToCheck.DrawRect.Height - ((float)gameobjectToCheck.DrawRect.Height - gameobjectToCheck.DrawOrigin.Y)) * gameobjectToCheck.scale < Sengine.ReferenceScreenRes.Y && vector.Y + ((float)gameobjectToCheck.DrawRect.Height - gameobjectToCheck.DrawOrigin.Y) * gameobjectToCheck.scale > 0f)
		{
			flag2 = true;
		}
		if (CheckX && !CheckY)
		{
			return flag;
		}
		if (!CheckX && CheckY)
		{
			return flag2;
		}
		return flag2 && flag;
	}

	public static void SetToHorizonRelativeForOffsetZoomOrigin(ref Vector2 vlocation, float ZDepth)
	{
		if (ZDepth != 0f)
		{
			Vector2 vector = Sengine.ZoomOrigin - Sengine.ReferenceScreenRes * 0.5f;
			vector *= ZDepth / (1f - ZDepth);
			vlocation += vector;
		}
	}

	public static Vector2 GetScreenSpaceToWorldSpaceWithDepth(Vector2 Position, float Depth)
	{
		Vector2 vector = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		float num = 1f;
		num = ((Depth == 1f) ? 0f : (1f / (1f - Depth)));
		return vector + (Position - new Vector2(Sengine.ZoomOrigin.X, Sengine.ZoomOrigin.Y)) * (1f / Sengine.WorldOriginandScale.Z) * num;
	}

	public static Vector2 TranslateScreenSpaceToWorldOffsetDistanceSpace(Vector2 Position, float ZDepth, bool Xonly = false, bool YOnlyNotCoded = false)
	{
		Vector2 vector = TranslateScreenSpaceToWorldSpace(Position);
		Vector2 result = Position - Sengine.ZoomOrigin;
		if (ZDepth == 1f)
		{
			ZDepth = 0f;
		}
		result *= 1f / (1f - ZDepth) * Sengine.WorldOriginandScale.Z;
		result.X += Sengine.WorldOriginandScale.X;
		result.Y += Sengine.WorldOriginandScale.Y;
		if (Xonly || YOnlyNotCoded)
		{
			if (Xonly)
			{
				result.Y = vector.Y;
			}
			else
			{
				result.X = vector.X;
			}
		}
		return result;
	}

	public static void TranslateWorldOffsetDistanceToScreenSpace(GameObject gameobject, out Vector2 TopLeft, out Vector2 BottomRight, bool XOnly = false, bool YOnly = false)
	{
		Vector2 vector = TranslateWorldOffsetDistanceToScreenSpace(gameobject.vLocation, gameobject.ZDepth_Inverted, XOnly, YOnly);
		TopLeft = vector - gameobject.DrawOrigin * gameobject.scale;
		BottomRight = vector + new Vector2((float)gameobject.DrawRect.Width - gameobject.DrawOrigin.X, (float)gameobject.DrawRect.Height - gameobject.DrawOrigin.Y) * gameobject.scale;
	}

	public static Vector2 TranslateWorldOffsetDistanceToScreenSpace(GameObject gameobject, bool XOnly = false, bool YOnly = false, float OffsetInWorldSpaceX = 0f, float OffsetInWorldSpaceY = 0f)
	{
		return TranslateWorldOffsetDistanceToScreenSpace(gameobject.vLocation, gameobject.ZDepth_Inverted, XOnly, YOnly, OffsetInWorldSpaceX, OffsetInWorldSpaceY);
	}

	public static Vector2 TranslateWorldOffsetDistanceToScreenSpace(Vector2 vLocation, float ZDepth_Inverted, bool XOnly = false, bool YOnly = false, float OffsetInWorldSpaceX = 0f, float OffsetInWorldSpaceY = 0f)
	{
		vLocation.X += OffsetInWorldSpaceX;
		vLocation.Y += OffsetInWorldSpaceY;
		Vector2 vector = vLocation - new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		vector *= ZDepth_Inverted;
		Vector2 location = vector + new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		if (XOnly)
		{
			location.Y = vLocation.Y;
		}
		if (YOnly)
		{
			location.X = vLocation.X;
		}
		return TranslateWorldSpaceToScreenSpace(location);
	}

	public static Vector2 TranslateScreenSpaceToWorldSpace(Vector2 TouchLocation)
	{
		TouchLocation = TranslateScreenSpaceToWorldSpaceCustomScale(TouchLocation, Sengine.WorldOriginandScale.Z);
		return TouchLocation;
	}

	public static Vector2 TranslateScreenSpaceToWorldSpaceCustomScale(Vector2 TouchLocation, float wscale)
	{
		Vector2 vector = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		Vector2 vector2 = Sengine.ZoomOrigin - Sengine.ReferenceScreenRes * 0.5f;
		Vector2 vector3 = Sengine.ZoomOrigin - TouchLocation;
		vector -= vector3 * (1f / wscale);
		return vector + vector2;
	}

	public static Vector2 TranslateScreenSpaceToWorldSpaceAtDepth(Vector2 TouchLocation, float Depth)
	{
		TouchLocation = TranslateScreenSpaceToWorldSpaceCustomScale(TouchLocation, Sengine.WorldOriginandScale.Z);
		return TranslateWorldPositionToWorldPositionAtDepth(TouchLocation, Depth);
	}

	public static Vector2 TranslateWorldPositionToWorldPositionAtDepth(Vector2 Position, float Depth)
	{
		if (Depth == 0f)
		{
			return Position;
		}
		Position *= 1f / Depth;
		return Position;
	}
}
