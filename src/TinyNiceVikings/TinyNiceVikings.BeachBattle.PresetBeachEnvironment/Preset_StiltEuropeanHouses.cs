using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class Preset_StiltEuropeanHouses
{
	internal static void SetUpStiltEuropeanHouses(ref BeachEnvironmentManager beachenvironment)
	{
		beachenvironment.beachsky = new BeachSky(SkyType.Sky01);
		beachenvironment.beach = new Beach(BeachGroundType.Castle, BattleFieldGroundType.MudGround, BattleFieldTopEdgeType.Grass, BeachWaterType.ClearBlue);
		beachenvironment.BeachLayerOne = new BGLayerOneManager();
		BeachBGLayerOnePiece beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GhibliCloud01);
		beachBGLayerOnePiece.vLocation.X = -300f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.GhibliCloud02);
		beachBGLayerOnePiece.vLocation.X = -700f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Mountains);
		beachBGLayerOnePiece.vLocation.Y += 17f;
		beachBGLayerOnePiece.vLocation.X = 50f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Mountains);
		beachBGLayerOnePiece.vLocation.Y += 17f;
		beachBGLayerOnePiece.vLocation.X = -300f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.FernsInBackground);
		beachBGLayerOnePiece.vLocation.X = 450f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpruceTree01);
		beachBGLayerOnePiece.vLocation.X = 430f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.EuropeanStiltHouse);
		beachBGLayerOnePiece.vLocation.Y += 52f;
		beachBGLayerOnePiece.vLocation.X = 250f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.EuropeanStiltHouse);
		beachBGLayerOnePiece.vLocation.X = 750f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Tree01);
		beachBGLayerOnePiece.vLocation.X = 720f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.SpruceTree02);
		beachBGLayerOnePiece.vLocation.X = 680f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Woodenplanks);
		beachBGLayerOnePiece.vLocation.X = 350f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
		beachBGLayerOnePiece = new BeachBGLayerOnePiece(BeachLayerOneObjecttype.Boats);
		beachBGLayerOnePiece.vLocation.X = -150f;
		beachenvironment.BeachLayerOne.layeronepieces.Add(beachBGLayerOnePiece);
	}
}
