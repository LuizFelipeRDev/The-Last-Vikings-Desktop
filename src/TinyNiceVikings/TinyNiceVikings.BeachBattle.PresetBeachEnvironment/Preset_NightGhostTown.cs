using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_NightGhostTown
{
	internal static void SetUpNightGhostTown(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky_NighPVPRaid);
		beachenvironment.beach = new Beach(BeachGroundType.GrayBrick, BattleFieldGroundType.GrayBrickGround, BattleFieldTopEdgeType.None, BeachWaterType.ClearBlue);
		beachenvironment.BeachLayerOne = new BGLayerOneManager();
		BeachBGLayerOnePiece beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpookyTreeline);
		beachBGLayerOnePiece.vLocation.X = -800f;
		beachBGLayerOnePiece.vLocation.Y += 22f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.NightMountain);
		beachBGLayerOnePiece.vLocation.X = 40f;
		beachBGLayerOnePiece.vLocation.Y += 45f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpookyCloud);
		beachBGLayerOnePiece.vLocation.X = 50f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpookyCloud);
		beachBGLayerOnePiece.vLocation.X = 580f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpookyCloud);
		beachBGLayerOnePiece.vLocation.X = -220f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpookyCloud);
		beachBGLayerOnePiece.vLocation.X = -500f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.NightTallGrass);
		beachBGLayerOnePiece.vLocation.X = 130f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.HauntedShrine);
		beachBGLayerOnePiece.vLocation.X = 130f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.HauntedHouse);
		beachBGLayerOnePiece.vLocation.X = 380f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.HeavyFog);
		beachBGLayerOnePiece.vLocation.X = 200f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.HeavyFog);
		beachBGLayerOnePiece.vLocation.X = 400f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.HeavyFog);
		beachBGLayerOnePiece.vLocation.X = 100f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
