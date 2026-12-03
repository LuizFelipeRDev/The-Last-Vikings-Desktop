using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_England13
{
	internal static void SetUpEngland13(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky01);
		beachenvironment.beach = new Beach(BeachGroundType.pebbles, BattleFieldGroundType.MudGround, BattleFieldTopEdgeType.YellowGrass, BeachWaterType.ClearBlue);
		beachenvironment.BeachLayerOne = new BGLayerOneManager();
		BeachBGLayerOnePiece beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GhibliCloud03);
		beachBGLayerOnePiece.vLocation.X = -100f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GhibliCloud01);
		beachBGLayerOnePiece.vLocation.X = -550f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.ChinaMountains);
		beachBGLayerOnePiece.vLocation.X = 200f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.ChinaMountains);
		beachBGLayerOnePiece.vLocation.X = -600f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.ChinaMountainsFront);
		beachBGLayerOnePiece.vLocation.X = 450f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.YellowSpruceTree01);
		beachBGLayerOnePiece.vLocation.X = 350f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.YellowSpruceTree02);
		beachBGLayerOnePiece.vLocation.X = 410f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Windmill);
		beachBGLayerOnePiece.vLocation.X = 380f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Redtree01);
		beachBGLayerOnePiece.vLocation.X = 570f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Redtree02);
		beachBGLayerOnePiece.vLocation.X = 680f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.YellowSpruceTree01);
		beachBGLayerOnePiece.vLocation.X = 820f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Logfence);
		beachBGLayerOnePiece.vLocation.X = 570f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Logfence);
		beachBGLayerOnePiece.vLocation.X = 690f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
