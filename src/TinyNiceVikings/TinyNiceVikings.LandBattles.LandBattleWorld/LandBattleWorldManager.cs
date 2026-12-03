using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.BackLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.FrontLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Grass;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Ground;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.LayoutData;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.MiddleLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Sky;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.LandBattles.LandBattleWorld;

internal class LandBattleWorldManager
{
	private WorldLayerManager layer_LandBattleBackLayer;

	private WorldLayerManager layer_LandBattleClouds;

	private WorldLayerManager layer_LandBattleFrontLayer;

	private WorldLayerManager layer_LandBattleGrass;

	private WorldLayerManager layer_LandBattleGround;

	private WorldLayerManager layer_LandBattleMiddleLayer;

	private WorldLayerManager layer_LandBattleSky;

	private static LandBattleBackLayerGetter Data_backlayer;

	private static LandBattleCloudGetter Data_Clouds;

	private static LandBattleFrontLayerGetter Data_FrontLayer;

	private static LandBattleGrasseGetter Data_Grass;

	private static LandBattleGroundGetter Data_Ground;

	private static LandBattleMiddleLayerGetter Data_MiddleLayer;

	private static LandBattleSkyGetter Data_Sky;

	public LandBattleWorldManager(int Stage, int Wave, float HorizonHeight)
	{
		if (Data_backlayer == null)
		{
			Data_Sky = new LandBattleSkyGetter();
			Data_backlayer = new LandBattleBackLayerGetter();
			Data_MiddleLayer = new LandBattleMiddleLayerGetter();
			Data_Clouds = new LandBattleCloudGetter();
			Data_FrontLayer = new LandBattleFrontLayerGetter();
			Data_Ground = new LandBattleGroundGetter();
			Data_Grass = new LandBattleGrasseGetter();
		}
		layer_LandBattleSky = new WorldLayerManager(0, SceneData.PixelScale, HorizonHeight, _ForceCoverScreen: false);
		layer_LandBattleBackLayer = new WorldLayerManager(50, SceneData.PixelScale, HorizonHeight);
		layer_LandBattleMiddleLayer = new WorldLayerManager(50, SceneData.PixelScale, HorizonHeight);
		layer_LandBattleFrontLayer = new WorldLayerManager(50, SceneData.PixelScale, HorizonHeight);
		layer_LandBattleGround = new WorldLayerManager(50, SceneData.PixelScale, HorizonHeight);
		layer_LandBattleClouds = new WorldLayerManager(50, SceneData.PixelScale, HorizonHeight);
		layer_LandBattleGrass = new WorldLayerManager(50, SceneData.PixelScale, HorizonHeight);
		int GapSet = 0;
		Vector3 Clr = Vector3.One;
		WorldLayerBehaviourType worldlayertype = WorldLayerBehaviourType.NoDistanceDraw;
		Data_Sky.GetGapsAndTint(Stage, Wave, ref GapSet, ref Clr, ref worldlayertype);
		layer_LandBattleSky.SetNewType(Data_Sky, (int)LandBattleLocationManager.Currentlandbattledata.SkyType, LandBattleLocationManager.Currentlandbattledata.SkyType != LandBattleSky.None, LandBattleZDepths.LandBattleSkyMin, LandBattleZDepths.LandBattleSkyMax, Clr, GapSet, worldlayertype, 0, 0, LandBattleLocationManager.Currentlandbattledata.CloudsVerticalOriginShiftMin, LandBattleLocationManager.Currentlandbattledata.CloudsVerticalOriginShiftMax);
		Data_backlayer.GetGapsAndTint(Stage, Wave, ref GapSet, ref Clr, ref worldlayertype);
		layer_LandBattleBackLayer.SetNewType(Data_backlayer, (int)LandBattleLocationManager.Currentlandbattledata.BackLayerType, LandBattleLocationManager.Currentlandbattledata.BackLayerType != LandBattleBackLayer.None, LandBattleZDepths.LandBattleBackLayerMin, LandBattleZDepths.LandBattleBackLayerMax, Clr, GapSet, worldlayertype, LandBattleLocationManager.Currentlandbattledata.MinBackLayerGap, LandBattleLocationManager.Currentlandbattledata.MaxBackLayerGap, LandBattleLocationManager.Currentlandbattledata.BackLayerVerticalOriginShiftMin, LandBattleLocationManager.Currentlandbattledata.BackLayerVerticalOriginShiftMax);
		Data_MiddleLayer.GetGapsAndTint(Stage, Wave, ref GapSet, ref Clr, ref worldlayertype);
		layer_LandBattleMiddleLayer.SetNewType(Data_MiddleLayer, (int)LandBattleLocationManager.Currentlandbattledata.MiddleLayerType, LandBattleLocationManager.Currentlandbattledata.MiddleLayerType != LandBattleMiddleLayer.None, LandBattleZDepths.LandBattleMiddleLayerMin, LandBattleZDepths.LandBattleMiddleLayerMax, Clr, GapSet, worldlayertype, LandBattleLocationManager.Currentlandbattledata.MinMiddleLayerGap, LandBattleLocationManager.Currentlandbattledata.MaxMiddleLayerGap, LandBattleLocationManager.Currentlandbattledata.MiddleLayerVerticalOriginShiftMin, LandBattleLocationManager.Currentlandbattledata.MiddleLayerVerticalOriginShiftMax);
		Data_FrontLayer.GetGapsAndTint(Stage, Wave, ref GapSet, ref Clr, ref worldlayertype);
		layer_LandBattleFrontLayer.SetNewType(Data_FrontLayer, (int)LandBattleLocationManager.Currentlandbattledata.FrontLayerType, LandBattleLocationManager.Currentlandbattledata.FrontLayerType != LandBattleFrontLayer.None, LandBattleZDepths.LandBattleFrontLayerMin, LandBattleZDepths.LandBattleFrontLayerMax, Clr, GapSet, worldlayertype, LandBattleLocationManager.Currentlandbattledata.MinFrontLayerGap, LandBattleLocationManager.Currentlandbattledata.MaxFrontLayerGap, LandBattleLocationManager.Currentlandbattledata.FrontLayerVerticalOriginShiftMin, LandBattleLocationManager.Currentlandbattledata.FrontLayerVerticalOriginShiftMax);
		Data_Ground.GetGapsAndTint(Stage, Wave, ref GapSet, ref Clr, ref worldlayertype);
		layer_LandBattleGround.SetNewType(Data_Ground, (int)LandBattleLocationManager.Currentlandbattledata.GroundType, LandBattleLocationManager.Currentlandbattledata.GroundType != LandBattleGround.None, LandBattleZDepths.LandBattleGroundMin, LandBattleZDepths.LandBattleGroundMax, Clr, GapSet, worldlayertype, 0, 0, 0, 0);
		Data_Grass.GetGapsAndTint(Stage, Wave, ref GapSet, ref Clr, ref worldlayertype);
		layer_LandBattleGrass.SetNewType(Data_Grass, (int)LandBattleLocationManager.Currentlandbattledata.grasstype, LandBattleLocationManager.Currentlandbattledata.grasstype != LandBattleGrass.None, LandBattleZDepths.LandBattleGrassMin, LandBattleZDepths.LandBattleGrassMax, Clr, GapSet, worldlayertype, LandBattleLocationManager.Currentlandbattledata.MinGrassGap, LandBattleLocationManager.Currentlandbattledata.MaxGrassGap, 0, 0);
	}

	public void UpdateLandBattleWorldManager(float DeltaTime)
	{
		layer_LandBattleSky.UpdateLayerManager(DeltaTime);
		layer_LandBattleBackLayer.UpdateLayerManager(DeltaTime);
		layer_LandBattleMiddleLayer.UpdateLayerManager(DeltaTime);
		layer_LandBattleFrontLayer.UpdateLayerManager(DeltaTime);
		layer_LandBattleGround.UpdateLayerManager(DeltaTime);
		layer_LandBattleGrass.UpdateLayerManager(DeltaTime);
	}

	public void DrawLandBattleWorldManager(SpriteBatch pointspritebatch)
	{
		layer_LandBattleSky.DrawLayerManager(pointspritebatch);
		layer_LandBattleBackLayer.DrawLayerManager(pointspritebatch);
		layer_LandBattleMiddleLayer.DrawLayerManager(pointspritebatch);
		layer_LandBattleFrontLayer.DrawLayerManager(pointspritebatch);
		layer_LandBattleGround.DrawLayerManager(pointspritebatch);
		layer_LandBattleGrass.DrawLayerManager(pointspritebatch);
	}

	public void PostDrawLandBattleWorldManager(SpriteBatch pointspritebatch)
	{
	}
}
