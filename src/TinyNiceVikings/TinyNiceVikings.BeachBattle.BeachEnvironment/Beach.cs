using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.BeachBattle.RandomizedBeachEnvironment;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World.MainLayer;

namespace TinyNiceVikings.BeachBattle.BeachEnvironment;

internal class Beach : GameObject
{
	public SeaManager seawatermanager;

	private Shore shore;

	private LandAfterBeach landafterbeach;

	public Beach(BeachGroundType beachgroundtye, BattleFieldGroundType battlefielsgroundtype, BattleFieldTopEdgeType battlefieldTopedgetype, BeachWaterType beachwatertype)
	{
		scale = SceneData.PixelScale;
		shore = new Shore(beachgroundtye, IsBattleFieldVersion: true);
		seawatermanager = new SeaManager(beachwatertype);
		landafterbeach = new LandAfterBeach((float)BeachBattleManager.ShorePoint + (float)shore.DrawRect.Width * shore.scale - 17f * shore.scale, battlefielsgroundtype, battlefieldTopedgetype);
	}

	public void UpdateBeach(float DeltaTime)
	{
		seawatermanager.Updatebeachwater(DeltaTime);
		shore.UpdateShore(DeltaTime, IsBattleFieldVersion: true);
	}

	public void DrawBeach(SpriteBatch pointspritebatch)
	{
		seawatermanager.Drawbeachwater(pointspritebatch);
		landafterbeach.DrawLandAfterBeach(pointspritebatch);
		shore.DrawShoreForBattlefield(pointspritebatch);
	}
}
