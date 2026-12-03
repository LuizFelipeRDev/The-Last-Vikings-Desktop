using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_AnthillDesert
{
	internal static void SetUpAnthillDesert(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky02);
		beachenvironment.beach = new Beach(BeachGroundType.SandWithFishingRods, BattleFieldGroundType.SandyGround, BattleFieldTopEdgeType.None, BeachWaterType.ClearBlue);
		beachenvironment.BeachLayerOne = new BGLayerOneManager();
		BeachBGLayerOnePiece beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.DesertMountain);
		beachBGLayerOnePiece.vLocation.X = -450f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.RuinBuilding01);
		beachBGLayerOnePiece.vLocation.X = 220f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.RuinBuilding02);
		beachBGLayerOnePiece.vLocation.X = 510f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SandHills);
		beachBGLayerOnePiece.vLocation.Y += 17f;
		beachBGLayerOnePiece.vLocation.X = -900f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SandHills);
		beachBGLayerOnePiece.vLocation.Y += 17f;
		beachBGLayerOnePiece.vLocation.X = -100f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Rock01);
		beachBGLayerOnePiece.vLocation.X = 370f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Deadtree);
		beachBGLayerOnePiece.vLocation.X = 400f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Rock02);
		beachBGLayerOnePiece.vLocation.X = 550f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Crates);
		beachBGLayerOnePiece.vLocation.X = 600f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Deadtree);
		beachBGLayerOnePiece.vLocation.X = 730f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
