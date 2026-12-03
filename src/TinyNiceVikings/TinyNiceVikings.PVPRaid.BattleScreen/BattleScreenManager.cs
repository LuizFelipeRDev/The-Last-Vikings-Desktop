using Microsoft.Xna.Framework.Graphics;
using Spring.Comms;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.PVPRaid.BattleScreen;

internal class BattleScreenManager
{
	private enum PVPBattleState
	{
		Starting_CameraLerpaingToLoot,
		RevealPlayer,
		RevealVs,
		RevealEnemyStrength,
		EnemyArmyRunIn,
		Fight,
		LosersRetreat,
		Results
	}

	private float BUGFIX_HACK_AutoEndBattleAFterThisTime;

	private PVPBattleState pvpbattlestate;

	public PVPBattleDisplayManager pvpbattledisplaymanager;

	public ArmyBoatAndBattleManager armyboatandbattlemanager;

	private bool BattleStarted;

	public bool BoatIsActive;

	public bool IsNemesisBattle;

	public BattleScreenManager(Player player)
	{
		BoatIsActive = false;
		BattleStarted = false;
		BUGFIX_HACK_AutoEndBattleAFterThisTime = 25f;
	}

	public void PlayerCompletedCharacterSelect_ActivateBoatNow(Player player)
	{
		BoatIsActive = true;
		armyboatandbattlemanager = new ArmyBoatAndBattleManager(player);
		pvpbattledisplaymanager = new PVPBattleDisplayManager(player);
	}

	public void StartBattle(Player player)
	{
		CheckNemesis(player);
		PVP_RaidCameraManager.SetCameraForStartOfBattle(IsNemesisBattle);
		BattleStarted = true;
		armyboatandbattlemanager.StartCameraTransitionToBattleFieldFromSea(IsNemesisBattle);
	}

	private void CheckNemesis(Player player)
	{
		IsNemesisBattle = false;
		bool HasThisID;
		string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		if (!HasThisID)
		{
			return;
		}
		for (int i = 0; i < OponentManager.currentoponent.NemesisUID.Count; i++)
		{
			if (thisUID == OponentManager.currentoponent.NemesisUID[i])
			{
				IsNemesisBattle = true;
				Gpgs_Battle.WasDefeatedAsNemesis();
			}
		}
	}

	public bool UpdatebattleScreenManager(float DeltaTime, Player player, out bool StartDetonatingLootNow)
	{
		bool result = false;
		StartDetonatingLootNow = false;
		if (IsNemesisBattle)
		{
			armyboatandbattlemanager.UpdateBoatBattleManagerForNemesis(DeltaTime);
		}
		else
		{
			result = pvpbattledisplaymanager.UpdatePVPBattleDisplayManager(DeltaTime, out var BeginFireingAtEachOtherNow, armyboatandbattlemanager.BattleWasCompleted, armyboatandbattlemanager.PlayerWonBattle, armyboatandbattlemanager.WasADraw, player, out StartDetonatingLootNow, armyboatandbattlemanager.gachagen);
			if (BeginFireingAtEachOtherNow)
			{
				armyboatandbattlemanager.StartBattle(player);
			}
		}
		if (BoatIsActive)
		{
			armyboatandbattlemanager.UpdateArmyBoatAndBattleManager(DeltaTime);
		}
		if (BUGFIX_HACK_AutoEndBattleAFterThisTime > 0f)
		{
			BUGFIX_HACK_AutoEndBattleAFterThisTime -= DeltaTime;
			if (BUGFIX_HACK_AutoEndBattleAFterThisTime <= 0f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawbattleScreenManager(SpriteBatch pointspritebatch)
	{
		if (BoatIsActive)
		{
			armyboatandbattlemanager.DrawArmyBoatAndBattleManager(pointspritebatch);
			pvpbattledisplaymanager.DrawPVPBattleDisplayManager(pointspritebatch);
		}
	}
}
