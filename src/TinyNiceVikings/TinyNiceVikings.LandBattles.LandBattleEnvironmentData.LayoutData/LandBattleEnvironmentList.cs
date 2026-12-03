using Microsoft.Xna.Framework;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.BackLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.FrontLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Grass;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Ground;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.MiddleLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Sky;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.LayoutData;

internal class LandBattleEnvironmentList
{
	public LandBattleSky SkyType;

	public LandBattleClouds CloudType;

	public LandBattleBackLayer BackLayerType;

	public LandBattleMiddleLayer MiddleLayerType;

	public LandBattleFrontLayer FrontLayerType;

	public LandBattleGround GroundType;

	public LandBattleGrass grasstype;

	public int MinCloudGap;

	public int MaxCloudGap;

	public int MinBackLayerGap;

	public int MaxBackLayerGap;

	public int MinMiddleLayerGap;

	public int MaxMiddleLayerGap;

	public int MinFrontLayerGap;

	public int MaxFrontLayerGap;

	public int MinGrassGap;

	public int MaxGrassGap;

	public Vector3 SkyTint;

	public Vector3 CloudTint;

	public Vector3 BackLayerTint;

	public Vector3 MiddleLayerTint;

	public Vector3 FrontLayerTint;

	public Vector3 grasstint;

	public Vector3 groundTint;

	public int CloudsVerticalOriginShiftMin;

	public int CloudsVerticalOriginShiftMax;

	public int BackLayerVerticalOriginShiftMin;

	public int BackLayerVerticalOriginShiftMax;

	public int MiddleLayerVerticalOriginShiftMin;

	public int MiddleLayerVerticalOriginShiftMax;

	public int FrontLayerVerticalOriginShiftMin;

	public int FrontLayerVerticalOriginShiftMax;

	public LandBattleEnvironmentList(LandBattleSky _SkyType, LandBattleClouds _CloudType, int _MinCloudGap, int _MaxCloudGap, LandBattleBackLayer _backlayertype, int _MinBackLayerGap, int _MaxBackLayerGap, LandBattleMiddleLayer _middlelayertype, int _MinMiddleLayerGap, int _MaxMiddleLayerGap, LandBattleFrontLayer _frontlayertype, int _MinFrontLayerGap, int _MaxFrontLayerGap, LandBattleGround _GroundType, LandBattleGrass _grasstype, int _MinGrassGap, int _MaxGrassGap, int _CloudsVerticalOriginShiftMin = 0, int _CloudsVerticalOriginShiftMax = 0, int _BackLayerVerticalOriginShiftMin = 0, int _BackLayerVerticalOriginShiftMax = 0, int _MiddleLayerVerticalOriginShiftMin = 0, int _MiddleLayerVerticalOriginShiftMax = 0, int _FrontLayerVerticalOriginShiftMin = 0, int _FrontLayerVerticalOriginShiftMax = 0)
	{
		SkyType = _SkyType;
		CloudType = _CloudType;
		BackLayerType = _backlayertype;
		MiddleLayerType = _middlelayertype;
		FrontLayerType = _frontlayertype;
		GroundType = _GroundType;
		grasstype = _grasstype;
		SkyTint = Vector3.One;
		CloudTint = Vector3.One;
		BackLayerTint = Vector3.One;
		MiddleLayerTint = Vector3.One;
		FrontLayerTint = Vector3.One;
		groundTint = Vector3.One;
		grasstint = Vector3.One;
		MinCloudGap = _MinCloudGap;
		MaxCloudGap = _MaxCloudGap;
		MinBackLayerGap = _MinBackLayerGap;
		MaxBackLayerGap = _MaxBackLayerGap;
		MinMiddleLayerGap = _MinMiddleLayerGap;
		MaxMiddleLayerGap = _MaxMiddleLayerGap;
		MinFrontLayerGap = _MinFrontLayerGap;
		MaxFrontLayerGap = _MaxFrontLayerGap;
		MinGrassGap = _MinGrassGap;
		MaxGrassGap = _MaxGrassGap;
		CloudsVerticalOriginShiftMin = _CloudsVerticalOriginShiftMin;
		CloudsVerticalOriginShiftMax = _CloudsVerticalOriginShiftMax;
		BackLayerVerticalOriginShiftMin = _BackLayerVerticalOriginShiftMin;
		BackLayerVerticalOriginShiftMax = _BackLayerVerticalOriginShiftMax;
		MiddleLayerVerticalOriginShiftMin = _MiddleLayerVerticalOriginShiftMin;
		MiddleLayerVerticalOriginShiftMax = _MiddleLayerVerticalOriginShiftMax;
		FrontLayerVerticalOriginShiftMin = _FrontLayerVerticalOriginShiftMin;
		FrontLayerVerticalOriginShiftMax = _FrontLayerVerticalOriginShiftMax;
	}
}
