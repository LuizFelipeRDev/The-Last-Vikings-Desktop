using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Economy;

internal class TargetRewards
{
	internal static int MaxRewards = 13;

	internal static int DoesThisLevelHaveASpecialTargetReward(int Wave, int townname)
	{
		int result = -1;
		townname += Wave * 25;
		townname++;
		if (townname > 0)
		{
			switch (townname)
			{
			case 5:
				result = 0;
				break;
			case 10:
				result = 1;
				break;
			case 15:
				result = 2;
				break;
			case 20:
				result = 3;
				break;
			case 25:
				result = 4;
				break;
			case 30:
				result = 5;
				break;
			case 35:
				result = 6;
				break;
			case 40:
				result = 7;
				break;
			case 45:
				result = 8;
				break;
			case 50:
				result = 9;
				break;
			}
			switch (townname)
			{
			case 60:
				result = 10;
				break;
			case 70:
				result = 11;
				break;
			case 80:
				result = 12;
				break;
			}
		}
		return result;
	}

	internal static void GetRewardToLevel(int RewardIndex, out int TownID, out int Wave)
	{
		TownID = 0;
		Wave = -1;
		switch (RewardIndex)
		{
		case 0:
			TownID = 5;
			Wave = 0;
			break;
		case 1:
			TownID = 10;
			Wave = 0;
			break;
		case 2:
			TownID = 15;
			Wave = 0;
			break;
		case 3:
			TownID = 20;
			Wave = 0;
			break;
		case 4:
			TownID = 25;
			Wave = 0;
			break;
		case 5:
			TownID = 5;
			Wave = 1;
			break;
		case 6:
			TownID = 10;
			Wave = 1;
			break;
		case 7:
			TownID = 15;
			Wave = 1;
			break;
		case 8:
			TownID = 20;
			Wave = 1;
			break;
		case 9:
			TownID = 25;
			Wave = 1;
			break;
		case 10:
			TownID = 10;
			Wave = 2;
			break;
		case 11:
			TownID = 20;
			Wave = 2;
			break;
		case 12:
			TownID = 5;
			Wave = 3;
			break;
		}
		TownID--;
		if (RewardIndex > 12)
		{
			RewardIndex = -1;
		}
	}

	internal static void GetRewardIndexToReward(int RewardIndex, ref BoatType boattypeforseabattle, ref Weapon weaponforlandbattle, ref HEROTYPE Heroforlandbattle, ref int HeroStones, ref int PetTokens, ref PETTYPE pettype, ref int AdditionalStminaNibblets)
	{
		boattypeforseabattle = BoatType.None;
		weaponforlandbattle = Weapon.None;
		Heroforlandbattle = HEROTYPE.None;
		pettype = PETTYPE.None;
		PetTokens = 0;
		HeroStones = 0;
		switch (RewardIndex)
		{
		case 0:
			boattypeforseabattle = BoatType.SecondBoat;
			AdditionalStminaNibblets = 5;
			break;
		case 1:
			boattypeforseabattle = BoatType.ThirdBoat;
			AdditionalStminaNibblets = 4;
			break;
		case 2:
			boattypeforseabattle = BoatType.FourthBoat;
			AdditionalStminaNibblets = 4;
			break;
		case 3:
			boattypeforseabattle = BoatType.FifthBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 4:
			boattypeforseabattle = BoatType.SixthBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 5:
			boattypeforseabattle = BoatType.SeventhBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 6:
			boattypeforseabattle = BoatType.EightBoat;
			AdditionalStminaNibblets = 5;
			break;
		case 7:
			boattypeforseabattle = BoatType.NinthBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 8:
			boattypeforseabattle = BoatType.TenthBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 9:
			boattypeforseabattle = BoatType.EleventhBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 10:
			boattypeforseabattle = BoatType.TwelfthBoat;
			AdditionalStminaNibblets = 2;
			break;
		case 11:
			boattypeforseabattle = BoatType.ThirteenthBoat_Hydra;
			AdditionalStminaNibblets = 2;
			break;
		case 12:
			boattypeforseabattle = BoatType.FourteenthBoat_Griffin;
			AdditionalStminaNibblets = 2;
			break;
		}
	}

	internal static Rectangle GetRewardIconRect(int RewardIndex, ref Texture2D texture)
	{
		Rectangle result = new Rectangle(0, 0, 33, 28);
		texture = AssetContainer.BoatSpriteSheet;
		switch (RewardIndex)
		{
		case 0:
			result = new Rectangle(0, 0, 33, 28);
			break;
		case 1:
			result = new Rectangle(34, 0, 39, 28);
			break;
		case 2:
			result = new Rectangle(74, 0, 35, 28);
			break;
		case 3:
			result = new Rectangle(110, 0, 34, 28);
			break;
		case 4:
			result = new Rectangle(146, 0, 34, 31);
			break;
		case 5:
			result = new Rectangle(181, 0, 37, 29);
			break;
		case 6:
			result = new Rectangle(219, 0, 72, 28);
			break;
		case 7:
			result = new Rectangle(292, 0, 41, 28);
			break;
		case 8:
			result = new Rectangle(334, 0, 46, 32);
			break;
		case 9:
			result = new Rectangle(381, 0, 44, 32);
			break;
		case 10:
			result = new Rectangle(511, 0, 58, 27);
			break;
		case 11:
			result = new Rectangle(426, 0, 39, 29);
			break;
		case 12:
			result = new Rectangle(466, 0, 44, 31);
			break;
		}
		return result;
	}
}
