using Microsoft.Xna.Framework;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.GenericUI;

internal class ColourData
{
	internal static float MultiplierForDarkeningColours = 0.4f;

	internal static Vector3 GreyTextColour = new Vector3(0.39607844f, 19f / 51f, 0.36862746f);

	internal static Vector3 GoldTextColour = new Vector3(62f / 85f, 0.56078434f, 0.2627451f);

	internal static Vector3 DarkerGoldTextColour = new Vector3(62f / 85f, 0.56078434f, 0.2627451f) * 0.7f;

	internal static Vector3 BrownTextColour = new Vector3(0.30980393f, 11f / 51f, 13f / 85f);

	internal static Vector3 GreyBrownTextColour = new Vector3(28f / 51f, 0.47843137f, 20f / 51f);

	internal static Vector3 BrightGoldTextColour = new Vector3(74f / 85f, 2f / 3f, 0.11764706f);

	internal static Vector3 PaleBrownTextColourForRouteIcons = new Vector3(29f / 85f, 0.29411766f, 19f / 85f);

	internal static Vector3 PaleGreyTextColourForRouteIcons = new Vector3(32f / 85f, 31f / 85f, 0.38039216f);

	internal static Vector3 StandardDarkBGCenter = new Vector3(10f / 51f, 0.1764706f, 12f / 85f);

	internal static Vector3 StandardDarkerBGEdge = new Vector3(0.1764706f, 8f / 51f, 0.11764706f);

	internal static Vector3 HeroSpecialPurpleTextColour = new Vector3(0.45490196f, 0.23529412f, 0.6509804f);

	internal static Vector3 WeaponPlacementGreenForWeaponsFrame = new Vector3(0.3f, 1f, 0.3f);

	internal static Vector3 MainRed = new Vector3(46f / 51f, 0.3529412f, 0.3529412f);

	internal static Vector3 DarkRed = new Vector3(20f / 51f, 5f / 51f, 5f / 51f);

	internal static Vector3 MainGreen = new Vector3(0.41960785f, 0.9137255f, 0.3529412f);

	internal static Vector3 DarkGreen = new Vector3(0f, 26f / 51f, 0f);

	internal static Vector3 MainOrange = new Vector3(0.8156863f, 0.57254905f, 16f / 85f);

	internal static Vector3 Peach = new Vector3(0.8980392f, 0.8156863f, 58f / 85f);

	internal static Vector3 HeroSoulBlue = new Vector3(20f / 51f, 56f / 85f, 0.8156863f);

	internal static Vector3 GetColourFromAttackTypoe(HeroSkillPrimaryType heroSkillPrimaryType)
	{
		return heroSkillPrimaryType switch
		{
			HeroSkillPrimaryType.Attack_Damage => MainRed, 
			HeroSkillPrimaryType.Critical => MainGreen, 
			_ => MainOrange, 
		};
	}

	internal static void SetRedBar(UI_Bar uibar)
	{
		uibar.SetUpColours(StandardDarkerBGEdge, StandardDarkBGCenter, MainRed, new Vector3(0.8156863f, 0.34901962f, 0.34901962f), new Vector3(42f / 85f, 0.1254902f, 0.1254902f));
	}

	internal static void SetGreenBar(UI_Bar uibar)
	{
		uibar.SetUpColours(StandardDarkerBGEdge, StandardDarkBGCenter, MainGreen, new Vector3(0.34901962f, 0.8156863f, 0.34901962f), new Vector3(0.1254902f, 42f / 85f, 0.1254902f));
	}

	internal static void SetBlueBar(UI_Bar uibar)
	{
		uibar.SetUpColours(StandardDarkerBGEdge, StandardDarkBGCenter, new Vector3(0.34901962f, 0.34901962f, 0.8156863f), new Vector3(0.34901962f, 0.34901962f, 0.8156863f), new Vector3(0.1254902f, 0.1254902f, 42f / 85f));
	}

	internal static void SetSuperGreenBar(UI_Bar uibar)
	{
		uibar.SetUpColours(StandardDarkerBGEdge, StandardDarkBGCenter, MainGreen, new Vector3(33f / 85f, 0.8156863f, 33f / 85f), new Vector3(14f / 85f, 62f / 85f, 14f / 85f));
	}

	internal static void SetOrangeBar(UI_Bar uibar)
	{
		uibar.SetUpColours(StandardDarkerBGEdge, StandardDarkBGCenter, MainOrange, new Vector3(76f / 85f, 0.6509804f, 4f / 15f), new Vector3(0.7372549f, 42f / 85f, 11f / 85f));
	}

	internal static void SetGreyBar(UI_Bar uibar)
	{
		uibar.SetUpColours(StandardDarkerBGEdge, StandardDarkBGCenter, new Vector3(0.47058824f, 0.47058824f, 0.47058824f), new Vector3(32f / 51f, 32f / 51f, 32f / 51f), new Vector3(0.35686275f, 0.35686275f, 0.35686275f));
	}

	internal static void SetTanBar(UI_Bar uibar)
	{
		uibar.SetUpColours(new Vector3(0.1764706f, 8f / 51f, 0.12156863f), new Vector3(10f / 51f, 0.1764706f, 7f / 51f), new Vector3(41f / 85f, 33f / 85f, 0.29411766f), new Vector3(0.57254905f, 41f / 85f, 0.39607844f), new Vector3(33f / 85f, 26f / 85f, 19f / 85f));
	}

	internal static Vector3 GetRarityColour(RarityDropType rarity)
	{
		Vector3 result = new Vector3(1f, 0f, 1f);
		switch (rarity)
		{
		case RarityDropType.Normal:
			result = new Vector3(0.3f, 0.2f, 0.15f);
			break;
		case RarityDropType.Rare:
			result = new Vector3(0f, 1f, 0f);
			break;
		case RarityDropType.VeryRare:
			result = new Vector3(0f, 0f, 1f);
			break;
		case RarityDropType.UltraRare:
			result = new Vector3(1f, 0.5f, 0f);
			break;
		}
		return result;
	}
}
