using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.LandBattles.igc.IGCHan;
using TinyNiceVikings.LandBattles.igc.IGCText;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

namespace TinyNiceVikings.LandBattles.igc;

internal class IGCManager
{
	internal static bool IGC_IsActive;

	private static List<string> texttosay = new List<string>();

	private static IGC_Handler igchandler;

	internal static void SetIGC(Character bossGuy, LandBattleEnemyUnit unittype, Player player)
	{
		IGC_IsActive = false;
		IGC_IsActive = IGCTextGetter.DoesThisBossHaveAnIGC(unittype, ref texttosay, player, out var IsShortLine);
		if (IGC_IsActive)
		{
			igchandler = new IGC_Handler(bossGuy, texttosay, unittype, IsShortLine);
		}
	}

	internal static void UpdateIGC(float DeltaTime, Character bossGuy, Player player)
	{
		if (igchandler.UpdateIGC_Handler(bossGuy, DeltaTime, player))
		{
			IGC_IsActive = false;
		}
	}

	internal static void DrawIGC(SpriteBatch pointspritebatch, Character bossGuy)
	{
		igchandler.DrawIGC_Handler(bossGuy, pointspritebatch);
	}
}
