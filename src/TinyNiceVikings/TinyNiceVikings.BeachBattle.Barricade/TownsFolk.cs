using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.LandBattles.LandBattleCombat;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class TownsFolk
{
	private CharacterMobMovementController mobcontroller;

	private float Timer;

	private bool AllHavePassedTheGate;

	public TownsFolk(TownName town, int Wave, Player player, bool treasuretrackeractive)
	{
		mobcontroller = new CharacterMobMovementController(BeachMobGenerator.GetMobForCurrentTown(town, Wave));
		Vector2 targetPoint = new Vector2(300f, 0f);
		if (treasuretrackeractive)
		{
			targetPoint = new Vector2(500f, 0f);
		}
		mobcontroller.SetMobPositionTarget(targetPoint, 300f, Instant: true);
		mobcontroller.SetFacingDIrection(FaceLeft: true);
		AllHavePassedTheGate = false;
	}

	public bool UpdateTownsFolk(float DeltaTime)
	{
		bool flag = false;
		float num = 1.7f;
		if (!BarricadeRenderManager.BarricadeIsActive)
		{
			num = 0.7f;
		}
		if (Timer < num)
		{
			Timer += DeltaTime;
			if (Timer >= num)
			{
				mobcontroller.SetMobPositionTarget(new Vector2(3000f, 0f), 300f);
			}
		}
		mobcontroller.UpdateCharacterMobMovementController(DeltaTime, null);
		if (!AllHavePassedTheGate)
		{
			flag = true;
			for (int i = 0; i < mobcontroller.MobGuys.Count; i++)
			{
				if (mobcontroller.MobGuys[i].vLocation.X < BarricadeObject.Xpos)
				{
					flag = false;
				}
			}
			if (flag)
			{
				AllHavePassedTheGate = true;
			}
		}
		return flag;
	}

	public void DrawTownsFolk(SpriteBatch pointspritebatch)
	{
		mobcontroller.DrawCharacterMobMovementController(pointspritebatch, null, null);
	}
}
