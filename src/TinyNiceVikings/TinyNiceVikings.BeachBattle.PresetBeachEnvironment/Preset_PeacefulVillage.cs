using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_PeacefulVillage
{
	internal static void SetUpPeacefulVillage(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky01);
		beachenvironment.beach = new Beach(BeachGroundType.Sand, BattleFieldGroundType.MossyGround, BattleFieldTopEdgeType.YellowGrass, BeachWaterType.ClearBlue);
		beachenvironment.BeachLayerOne = new BGLayerOneManager();
		BeachBGLayerOnePiece beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GhibliCloud01);
		beachBGLayerOnePiece.vLocation.X = -400f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GhibliCloud02);
		beachBGLayerOnePiece.vLocation.X = -700f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Mountains);
		beachBGLayerOnePiece.vLocation.Y += 17f;
		beachBGLayerOnePiece.vLocation.X = 150f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Mountains);
		beachBGLayerOnePiece.vLocation.Y += 17f;
		beachBGLayerOnePiece.vLocation.X = -200f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.TallGrass);
		beachBGLayerOnePiece.vLocation.X = 350f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.YellowSpruceTree01);
		beachBGLayerOnePiece.vLocation.X = 320f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GiantTree);
		beachBGLayerOnePiece.vLocation.X = 590f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpruceTree02);
		beachBGLayerOnePiece.vLocation.X = 700f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GrassBridge);
		beachBGLayerOnePiece.vLocation.X = 360f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Windmill);
		beachBGLayerOnePiece.vLocation.X = 700f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
