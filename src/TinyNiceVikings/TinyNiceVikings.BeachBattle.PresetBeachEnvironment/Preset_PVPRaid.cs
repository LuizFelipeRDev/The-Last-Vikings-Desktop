using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_PVPRaid
{
	internal static void SetUpPVPRaid(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky_NighPVPRaid);
		beachenvironment.beach = new Beach(BeachGroundType.PVPRaid_GroundTime, BattleFieldGroundType.PVP_Raid, BattleFieldTopEdgeType.PVP_Rad, BeachWaterType.PvPRaid_NightWater);
		beachenvironment.BeachLayerOne = new BGLayerOneManager();
		BeachBGLayerOnePiece beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.NightMountain);
		beachBGLayerOnePiece.vLocation.X = 300f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.NightTree01);
		beachBGLayerOnePiece.vLocation.X = 450f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.NightTree02);
		beachBGLayerOnePiece.vLocation.X = 850f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.TreasurePile01);
		beachBGLayerOnePiece.vLocation.X = 400f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.TreasurePile02);
		beachBGLayerOnePiece.vLocation.X = 950f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
