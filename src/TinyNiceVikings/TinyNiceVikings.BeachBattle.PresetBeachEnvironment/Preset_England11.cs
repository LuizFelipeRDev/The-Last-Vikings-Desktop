using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_England11
{
	internal static void SetUpEngland11(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky01);
		beachenvironment.beach = new Beach(BeachGroundType.Sand, BattleFieldGroundType.MudGround, BattleFieldTopEdgeType.YellowGrass, BeachWaterType.ClearBlue);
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
		beachBGLayerOnePiece.vLocation.X = 200f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GiantTree);
		beachBGLayerOnePiece.vLocation.X = 50f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.LittleHill);
		beachBGLayerOnePiece.vLocation.X = 550f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.TallGrass);
		beachBGLayerOnePiece.vLocation.X = 300f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
