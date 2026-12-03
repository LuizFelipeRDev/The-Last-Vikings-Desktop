using System.Collections.Generic;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class IGCTextGetter
{
	internal static bool DoesThisBossHaveAnIGC(LandBattleEnemyUnit unittype, ref List<string> TextToSay, Player player, out bool IsShortLine)
	{
		bool result = false;
		IsShortLine = false;
		switch (unittype)
		{
		case LandBattleEnemyUnit.FirstTownVillageBoss:
			result = FirstBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.SecondTownForestBoss:
			result = SecondTownForestBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.CowWhisperer:
			result = CowWhisperer.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.Odysseus:
			result = Odysseus.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.RedSiegeTowerCommander:
			result = RedSiegeTowerCommander.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.ValkyrieLeader:
			result = ValkyrieLeader.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.CaptainToad:
			result = ToadBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.HorusWithHorses:
			result = HorusWithHorses.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.Ben:
			result = Ben.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.AntHillBoss:
			result = AntHillBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.Sasquash:
			result = Sasquatch.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.GhostBoss:
			result = GhostVikingBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.ForestTribalLeader:
			result = TribaleDwellerBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.TinyDiceAdventurer:
			result = TinyDiceAdventurer.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.BlueCastleKnights:
			result = BlueCastleKnights.GetCutSceneDialogue(ref TextToSay, player);
			IsShortLine = true;
			break;
		case LandBattleEnemyUnit.GiantQueenBee:
			result = GiantQueenBee.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.CastleKnights01:
			result = CastleKnights01.GetCutSceneDialogue(ref TextToSay, player);
			IsShortLine = true;
			break;
		case LandBattleEnemyUnit.BlueSkyDragon:
			result = BlueSkyDragon.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.NatAndHrimFaxi:
			result = NatAndHrimFaxi.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.WhiteDragon:
			result = WhiteDragon.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.GoldenCastleCommander:
			result = GoldenCastleCommander.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.MooseBoss:
			result = MooseBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.Yeti:
			result = Yeti.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.DwarfKnightBoss:
			result = DwarfKnightBoss.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.SilverGoldCastleKnights:
			result = SilverGoldCastleKnights.GetCutSceneDialogue(ref TextToSay, player);
			IsShortLine = true;
			break;
		case LandBattleEnemyUnit.TeepeeVillagers:
			result = TeepeeVillagers.GetCutSceneDialogue(ref TextToSay, player);
			IsShortLine = true;
			break;
		case LandBattleEnemyUnit.MonsterBreeder:
			result = MonsterBreeder.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.NeolithicTownHero:
			result = NeolithicTownHero.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.BlackHornLeaderWithHoggly:
			result = BlackHornLeaderWithHoggly.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.NeolithicTownHero2:
			result = NeolithicTownHero2.GetCutSceneDialogue(ref TextToSay, player);
			break;
		case LandBattleEnemyUnit.PlantationOwner:
			result = PlantationOwner.GetCutSceneDialogue(ref TextToSay, player);
			break;
		}
		return result;
	}
}
