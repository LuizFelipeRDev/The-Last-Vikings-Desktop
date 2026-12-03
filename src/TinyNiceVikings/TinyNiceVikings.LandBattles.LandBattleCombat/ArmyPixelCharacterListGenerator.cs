using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.LandBattles.LandBattleCombat.WorldScroll;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class ArmyPixelCharacterListGenerator
{
	internal static List<LandBattaleCharacterPair_HeroNameAndHero> HeroesFromLastArmyConstructed;

	internal static List<Character> GetPlayerLandBattleArmy(Player player, ref int NormalVikings)
	{
		HeroesFromLastArmyConstructed = new List<LandBattaleCharacterPair_HeroNameAndHero>();
		int num = 0;
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
		{
			num = 15;
		}
		NormalVikings = 0;
		List<Character> list = new List<Character>();
		player.playerarmy.armyinBoat.CheckLandBattleUnitCount(player);
		int num2 = 0;
		for (int i = 0; i < player.playerarmy.armyinBoat.LANDBATTLE_TotalUnits_IncludingHeroes; i++)
		{
			if (i >= player.playerarmy.armyinBoat.LANDBATTLE_TotalUnits_IncludingHeroes - player.herostatusinfo.HeroesForLandBattles.Count)
			{
				Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
				Character character = new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.HeroesForLandBattles[num2], ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForLandBattles[num2]].GetEvolutionLevel() == 1), Game1.Rnd, SceneData.PixelScale, 150f, 0.5f);
				LandBattaleCharacterPair_HeroNameAndHero item = new LandBattaleCharacterPair_HeroNameAndHero(character, (HEROTYPE)player.herostatusinfo.HeroesForLandBattles[num2]);
				HeroesFromLastArmyConstructed.Add(item);
				character.SetTextureToUse(DrawWithThisTexture);
				list.Add(character);
				num2++;
			}
			else if (NormalVikings < player.playerarmy.getCurrentTotalUnitsInBaseCamp())
			{
				NormalVikings++;
				Character randomViking = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true);
				randomViking.SetTextureToUse(AssetContainer.PeopleSheet);
				list.Add(randomViking);
			}
		}
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				list.Add(GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true));
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			list[k].bActive = true;
			float num3 = Game1.Rnd.Next(900, 1100);
			num3 *= 0.001f;
			list[k].WalkSpeed = WorldCameraController.ScrollSpeed * num3;
			list[k].WillWorldOffsetDraw = true;
		}
		return list;
	}

	internal static void CheckRunSpeedsInLandBattle(List<Character> characters)
	{
		for (int i = 0; i < characters.Count; i++)
		{
			if (characters[i].bActive && RenderMath.TranslateWorldSpaceToScreenSpace(characters[i].vLocation).X < 0f)
			{
				float num = Game1.Rnd.Next(1100, 1200);
				num *= 0.001f;
				characters[i].WalkSpeed = WorldCameraController.ScrollSpeed * num;
			}
		}
	}
}
