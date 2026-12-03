using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon.HeroGacha;
using TinyNiceVikings.Gashapon.PetG;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Spinner;

internal class LandBattleRectangleGetter
{
	internal static bool PlayerGotHero;

	internal static bool PlayerGotPetToken;

	internal static bool PlayerGotRecruits;

	private static List<Rectangle> recatangles;

	private static List<Texture2D> textures;

	internal static Texture2D CurrentTexture;

	internal static bool DraingPetOrHero;

	private static int Result;

	internal static void SetUpLandBattleRectangleGetter(int _Result, ref float Scale)
	{
		Result = _Result;
		CurrentTexture = AssetContainer.UISheet;
		int indexForTown = RouteSelectionManager.GetIndexForTown();
		int currentWave = RouteSelectionManager.CurrentWave;
		recatangles = new List<Rectangle>();
		textures = new List<Texture2D>();
		PetCoinGacha petCoinGacha = new PetCoinGacha();
		List<PetGachaData> list = petCoinGacha.Getallpetsthatcanbefoundhere(indexForTown, currentWave);
		int num = 0;
		float num2 = 0f;
		Texture2D texture2D = null;
		Weapon weapon = Weapon.None;
		for (int i = 0; i < list.Count; i++)
		{
			recatangles.Add(PetData.GetPetTokenRectangle(list[i].pettype));
			textures.Add(AssetContainer.UISheet);
		}
		List<HEROTYPE> allheroesFromThisTown = heroGachaCalculator.GetAllheroesFromThisTown((TownName)indexForTown, currentWave);
		for (int j = 0; j < allheroesFromThisTown.Count; j++)
		{
			Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
			recatangles.Add(HeroData.GetHeroPortraitRectangle(allheroesFromThisTown[j], ref DrawWithThisTexture));
			textures.Add(DrawWithThisTexture);
		}
	}

	internal static Rectangle GetLatestLandBattleRectangle(ref int PreviousRandomIndex, bool ForceToFinal, ref float scale)
	{
		DraingPetOrHero = false;
		bool flag = Game1.Rnd.Next(0, 2) == 0 || recatangles.Count == 0;
		if (ForceToFinal)
		{
			if (PlayerGotRecruits)
			{
				flag = true;
			}
			if (PlayerGotHero)
			{
				flag = false;
			}
			if (PlayerGotPetToken)
			{
				flag = false;
			}
		}
		Rectangle result;
		if (flag)
		{
			int num = PreviousRandomIndex;
			while (PreviousRandomIndex == num)
			{
				PreviousRandomIndex = Game1.Rnd.Next(0, 4);
			}
			if (ForceToFinal)
			{
				PreviousRandomIndex = Result;
			}
			result = GashaponData.GetDrawRectForRecruit((RecruitDrop)PreviousRandomIndex);
			CurrentTexture = AssetContainer.UISheet;
		}
		else
		{
			bool flag2 = false;
			if (recatangles.Count == 1)
			{
				flag2 = true;
				PreviousRandomIndex = 0;
			}
			while (!flag2)
			{
				int num2 = Game1.Rnd.Next(0, recatangles.Count);
				if (num2 != PreviousRandomIndex)
				{
					flag2 = true;
					PreviousRandomIndex = num2;
				}
			}
			DraingPetOrHero = true;
			result = recatangles[PreviousRandomIndex];
			CurrentTexture = textures[PreviousRandomIndex];
			if (ForceToFinal)
			{
				if (PlayerGotHero)
				{
					CurrentTexture = AssetContainer.PeopleSheet;
					result = HeroData.GetHeroPortraitRectangle((HEROTYPE)Result, ref CurrentTexture);
				}
				else
				{
					int num3 = 0;
					float num4 = 0f;
					Weapon weapon = Weapon.None;
					result = PetData.GetPetTokenRectangle((PETTYPE)Result);
					CurrentTexture = AssetContainer.UISheet;
					scale = 2f;
				}
			}
		}
		return result;
	}
}
