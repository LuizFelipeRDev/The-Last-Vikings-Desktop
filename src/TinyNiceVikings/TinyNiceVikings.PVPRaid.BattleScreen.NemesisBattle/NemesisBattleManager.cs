using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.PVPRaid.BattleScreen.NemesisBattle;

internal class NemesisBattleManager
{
	private NemesisInventoryManager nemesisinventory;

	private NemesisMonsterManager namesismonstermanager;

	private NemesisBattleSTate battlestate;

	private NemesisHUD nemesishud;

	private float Timer;

	private bool Exiting;

	private bool LaunchedVikings;

	public NemesisBattleManager(Player player)
	{
		nemesisinventory = new NemesisInventoryManager(player);
		namesismonstermanager = new NemesisMonsterManager((NemesisAvatarType)OponentManager.currentoponent.NemesisAvatarIndex);
		Exiting = false;
		battlestate = NemesisBattleSTate.Start;
		Timer = 0f;
		nemesishud = new NemesisHUD();
		LaunchedVikings = false;
	}

	public void UpdateNemesisBattleManager(float DeltaTime, ArmyBoatAndBattleManager armyboatandbattlemanager, BeachEnvironmentManager beachenvironmentmanaer, Player player)
	{
		if (battlestate == NemesisBattleSTate.Start)
		{
			Timer += DeltaTime;
			if (Timer > 0.8f)
			{
				beachenvironmentmanaer.beachsky.SetColours(TargetColoursOnly: true, 1f, 1f, 0.2f, 0.2f, 1f, 0.2f, 0.2f);
				Vector3 vector = new Vector3(1f, 0.5f, 0.5f);
				beachenvironmentmanaer.beach.seawatermanager.SetBeachColours(1f, vector);
				battlestate = NemesisBattleSTate.MonsterComing;
				armyboatandbattlemanager.boatmanager.watersplashManager.SetNewColour(vector, 1f);
				Timer = 0f;
			}
		}
		if (battlestate == NemesisBattleSTate.MonsterComing)
		{
			Timer += DeltaTime;
			if (Timer > 0.2f)
			{
				nemesishud.Activate(nemesisinventory);
			}
			if (Timer > 1.1f && !LaunchedVikings)
			{
				armyboatandbattlemanager.LaunchVikings();
				LaunchedVikings = true;
			}
			if (Timer > 1.8f)
			{
				battlestate = NemesisBattleSTate.VikingsLaunching;
			}
		}
		if (battlestate == NemesisBattleSTate.VikingsLaunching)
		{
		}
		bool flag = nemesishud.UpdateNemesisHUD(DeltaTime, player);
		namesismonstermanager.UpdateNemesisMonsterManager(DeltaTime);
		beachenvironmentmanaer.beachsky.UpdateColours(DeltaTime);
		beachenvironmentmanaer.beach.seawatermanager.UpdateColours(DeltaTime);
		if (flag && !Exiting)
		{
			Exiting = true;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MenuSetUp;
		}
	}

	public void PreDrawNemesisBattleManager(SpriteBatch pointspritebatch)
	{
		namesismonstermanager.DrawNemesisMonsterManager(pointspritebatch);
		nemesishud.PreDrawNemesisHUD(pointspritebatch);
	}

	public void DrawNemesisBattleManager(SpriteBatch pointspritebatch)
	{
		nemesishud.DrawNemesisHUD(pointspritebatch);
	}
}
