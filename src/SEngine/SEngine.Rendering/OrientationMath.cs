using System;
using Microsoft.Xna.Framework;

namespace SEngine.Rendering;

public class OrientationMath
{
	internal static void CalculatAspectRatios(Vector2 ScreenResolution)
	{
		float num = Math.Max(ScreenResolution.X, ScreenResolution.Y);
		float num2 = Math.Min(ScreenResolution.X, ScreenResolution.Y);
		Sengine.GreaterAspectRatio = num / num2;
		Sengine.LesserAspectRatio = num2 / num;
	}

	public static float GetVerticalPositionInPortrait_allignToTopOfScreen(float YPosInLandscape)
	{
		if (Orientation.IsLandscape)
		{
			return YPosInLandscape;
		}
		return YPosInLandscape * Sengine.BaseDownwardsDifferentialBetweenRotations;
	}

	public static float GetVerticalBetweenObjects(float LengthInScreenSpace_AtNativeLandscapeRes)
	{
		if (Orientation.IsLandscape)
		{
			return LengthInScreenSpace_AtNativeLandscapeRes * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		LengthInScreenSpace_AtNativeLandscapeRes = GetScaleToMatchRotation(LengthInScreenSpace_AtNativeLandscapeRes);
		return LengthInScreenSpace_AtNativeLandscapeRes * Sengine.BaseDownwardsDifferentialBetweenRotations * Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant;
	}

	public static float Depricated_GetVerticalDifferenceBetweenTwoObjects(float LengthInScreenSpace_AtNativeLandscapeRes, bool AdjustForAspectRatio = false)
	{
		if (Orientation.IsLandscape)
		{
			return LengthInScreenSpace_AtNativeLandscapeRes * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		float num = LengthInScreenSpace_AtNativeLandscapeRes * GetFloatToMatchLowerRotation(1f) * Sengine.DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant;
		if (AdjustForAspectRatio)
		{
			num *= Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y;
		}
		return num;
	}

	public static float GetScaleToMatchRotation(float DefaultLandscapeScale, bool ScaleDownward = false)
	{
		if (Orientation.IsLandscape)
		{
			return DefaultLandscapeScale;
		}
		if (ScaleDownward)
		{
			return DefaultLandscapeScale * Sengine.LesserAspectRatio;
		}
		return DefaultLandscapeScale * Sengine.GreaterAspectRatio;
	}

	public static float GetFloatToMatchLowerRotation(float ValueToReduceIsPortrait, bool IncludeRatioCalculations = false)
	{
		if (Orientation.IsLandscape)
		{
			if (IncludeRatioCalculations)
			{
				return ValueToReduceIsPortrait * Sengine.ScreenRationReductionMultiplier.Y;
			}
			return ValueToReduceIsPortrait;
		}
		if (IncludeRatioCalculations)
		{
			return ValueToReduceIsPortrait * Sengine.LesserAspectRatio * Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant;
		}
		return ValueToReduceIsPortrait * Sengine.LesserAspectRatio;
	}

	public static float GetResolutionSnappedScaleToMatchRotation(float BaseScale)
	{
		float num = Game1.ScreenResolution.X / Sengine.ReferenceScreenRes.X;
		if (!Orientation.IsLandscape)
		{
			BaseScale *= Sengine.GreaterAspectRatio;
		}
		return (float)Math.Round(BaseScale * num) * (Sengine.ReferenceScreenRes.X / Game1.ScreenResolution.X);
	}

	public static float getThisLandscapeverticalScaleToMacthResizedVector(float VectorScaleY)
	{
		VectorScaleY = ((Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y != 1f) ? (VectorScaleY * Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y) : (VectorScaleY * Sengine.BaseUpwardsDifferentialBetweenRotations));
		return VectorScaleY;
	}

	public static Vector2 GetPortraitVectorToKeepRatio_PortraitOnly(Vector2 vScale, bool ScaleUpToFit = true, bool PortraitWillScaleOnX = true)
	{
		float y = Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y;
		float baseUpwardsDifferentialBetweenRotations = Sengine.BaseUpwardsDifferentialBetweenRotations;
		vScale = ((Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y != 1f) ? new Vector2(vScale.X * Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y, vScale.Y) : new Vector2(vScale.X * Sengine.BaseUpwardsDifferentialBetweenRotations, vScale.Y));
		vScale *= Sengine.ScreenRationReductionMultiplier.Y;
		return vScale;
	}

	public static Vector2 GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(Vector2 SizeInLandscape, bool RetainSquare = true, bool ScaleUpForPortrait = false, bool IfNotScaleUpForPortrait_MakeLandscapeBiggerToMatchPortraitScaleUp = true)
	{
		if (Orientation.IsLandscape)
		{
			if (!RetainSquare && IfNotScaleUpForPortrait_MakeLandscapeBiggerToMatchPortraitScaleUp)
			{
				SizeInLandscape.X *= Sengine.ScreenRationReductionMultiplier.Y;
			}
			if (RetainSquare)
			{
				SizeInLandscape.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			}
		}
		else
		{
			if (ScaleUpForPortrait)
			{
				SizeInLandscape *= Game1.ScreenResolution.Y / Game1.ScreenResolution.X;
			}
			else
			{
				SizeInLandscape *= Sengine.X_YMultiplier_ForcreatingSomething768X1024_AndExpectingItToBeTheFullScreenInPortrait;
			}
			if (RetainSquare)
			{
				SizeInLandscape.Y *= Sengine.ScreenRationReductionMultiplier.Y;
			}
		}
		return SizeInLandscape;
	}

	public static Vector2 GetThisVScaleVectorForOrientation_GETRIDOFTHIS_IT_IS_SHIT(Vector2 vScale, bool ScaleUpToFit = true, bool PortraitWillScaleOnX = true)
	{
		if (Orientation.IsLandscape)
		{
			if (ScaleUpToFit)
			{
				vScale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			}
			else
			{
				vScale.X *= Sengine.ScreenRationReductionMultiplier.Y;
			}
		}
		else if (PortraitWillScaleOnX)
		{
			if (ScaleUpToFit)
			{
				float num = Game1.ScreenResolution.X / Sengine.ReferenceScreenRes.Y;
				vScale *= Sengine.BaseUpwardsDifferentialBetweenRotations * num;
				vScale *= Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant;
				vScale.Y *= Sengine.ScreenRationReductionMultiplier.Y;
			}
			else
			{
				vScale.Y *= Sengine.ScreenRationReductionMultiplier.Y;
			}
		}
		else if (ScaleUpToFit)
		{
			vScale.X *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		else
		{
			vScale.Y *= Sengine.ScreenRationReductionMultiplier.Y;
		}
		return vScale;
	}
}
