using Microsoft.Xna.Framework;
using SEngine.Lerp;

namespace SEngine;

public class Sengine
{
	public static Vector2 ReferenceScreenRes = new Vector2(1024f, 768f);

	public static Vector2 HalfReferenceScreenRes = ReferenceScreenRes * 0.5f;

	public static Vector2 ScreenRatioUpwardsMultiplier;

	public static Vector2 ScreenRationReductionMultiplier;

	public static Vector2 SPLITSCREEN_UpperScreenRatioUpwardsMultiplier;

	public static Vector2 SPLITSCREEN_UpperScreenRationReductionMultiplier;

	public static Vector2 SPLITSCREEN_LowerScreenRatioUpwardsMultiplier;

	public static Vector2 SPLITSCREEN_LowerScreenRationReductionMultiplier;

	public static float UltraWideSreenUpwardsMultiplier = 1f;

	public static float UltraWideSreenDownardsMultiplier = 1f;

	public static Vector2 X_YMultiplier_ForcreatingSomething768X1024_AndExpectingItToBeTheFullScreenInPortrait;

	public static float BaseUpwardsDifferentialBetweenRotations;

	public static float BaseDownwardsDifferentialBetweenRotations;

	public static float DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant;

	public static float DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant;

	public static Vector2 Portrait_ScreenRatioUpwardsMultiplier;

	public static Vector2 Portrait_ScreenRationReductionMultiplier;

	public static Vector3 WorldOriginandScale;

	public static Vector3 TargetWorldOriginandScale;

	public static Vector2 WorldOriginMovementThisFrame;

	internal static LerpHandler_Vector3 CameraLerper;

	public static Vector2 ZoomOrigin;

	public static Vector2 ZoomOriginDrawOffset;

	public static Vector2 CamLeftRightInWorldSpace;

	public static Vector2 CamTopBottomInWorldSpace;

	public static readonly float TargetGreaterAspectRatio = 1.3333334f;

	public static readonly float TargetLesserAspectRatio = 0.75f;

	public static int CurrentViewPort;

	public static int NumberOfUpdates;

	public static float GreaterAspectRatio { get; internal set; }

	public static float LesserAspectRatio { get; internal set; }
}
