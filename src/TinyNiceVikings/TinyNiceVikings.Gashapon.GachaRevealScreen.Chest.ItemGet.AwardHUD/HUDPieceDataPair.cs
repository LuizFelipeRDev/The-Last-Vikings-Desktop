using Microsoft.Xna.Framework;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet.AwardHUD;

internal class HUDPieceDataPair
{
	public string Description;

	public HUDPIECTYPE hudpricetype;

	public HUDPieceDataPair(string _Description, HUDPIECTYPE _hudpricetype)
	{
		Description = _Description;
		hudpricetype = _hudpricetype;
	}

	internal static void GetColoursForHudPieceType(ref Vector3 FrameColour, ref Vector3 FrameMiddleColour, ref Vector3 MiddleColor, HUDPIECTYPE _hudpricetype)
	{
		switch (_hudpricetype)
		{
		case HUDPIECTYPE.HeroHeading:
			MiddleColor = new Vector3(0.77f, 0.4f, 0.9f);
			FrameColour = new Vector3(0.7f, 0.2f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.12f, 0.25f);
			break;
		case HUDPIECTYPE.HeroName:
			MiddleColor = new Vector3(0.77f, 0.4f, 0.9f);
			FrameColour = new Vector3(0.7f, 0.2f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.12f, 0.25f);
			break;
		case HUDPIECTYPE.Stat_Damage:
			MiddleColor = new Vector3(0.67f, 0.14f, 0.14f);
			FrameColour = new Vector3(0.85f, 0.7f, 0.4f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.Stat_Crit:
			MiddleColor = new Vector3(0.8f, 0.57f, 0.2f);
			FrameColour = new Vector3(0.85f, 0.7f, 0.4f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.Stat_Eva:
			MiddleColor = new Vector3(0.14f, 0.67f, 0.14f);
			FrameColour = new Vector3(0.85f, 0.7f, 0.4f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.WeaponName:
			MiddleColor = new Vector3(1f, 0.7f, 0.3f);
			FrameColour = new Vector3(1f, 0.7f, 0.3f);
			FrameMiddleColour = new Vector3(0.47f, 0.24f, 0f);
			break;
		case HUDPIECTYPE.WepoanHeading:
			MiddleColor = new Vector3(1f, 0.7f, 0.3f);
			FrameColour = new Vector3(1f, 0.7f, 0.3f);
			FrameMiddleColour = new Vector3(0.47f, 0.24f, 0f);
			break;
		case HUDPIECTYPE.ResourceHeading:
			MiddleColor = new Vector3(0.23f, 0.65f, 1f);
			FrameColour = new Vector3(0.23f, 0.65f, 1f);
			FrameMiddleColour = new Vector3(0.05f, 0.27f, 0.46f);
			break;
		case HUDPIECTYPE.NailsCount:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.WoodCount:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.ClothCount:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.RopeCount:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.GoldHeading:
			MiddleColor = new Vector3(1f, 0.9f, 0f);
			FrameColour = new Vector3(1f, 0.9f, 0f);
			FrameMiddleColour = new Vector3(0.5f, 0.4f, 0f);
			break;
		case HUDPIECTYPE.GoldCount:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.PremiumHeading:
			MiddleColor = new Vector3(1f, 0.9f, 0f);
			FrameColour = new Vector3(1f, 0.9f, 0f);
			FrameMiddleColour = new Vector3(0.5f, 0.4f, 0f);
			break;
		case HUDPIECTYPE.PremiumCount:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.PetToken:
			MiddleColor = new Vector3(0.7f, 0.5f, 0.24f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(0.2f, 0.18f, 0.14f);
			break;
		case HUDPIECTYPE.HeroSoulsHeading:
			MiddleColor = new Vector3(26f / 51f, 66f / 85f, 0.972549f);
			FrameColour = new Vector3(26f / 51f, 66f / 85f, 0.972549f);
			FrameMiddleColour = ColourData.HeroSoulBlue * 0.3f;
			break;
		case HUDPIECTYPE.HeroDuplicate:
			MiddleColor = new Vector3(0.77f, 0.4f, 0.9f) * 0.7f;
			FrameColour = new Vector3(0.7f, 0.2f, 1f) * 0.7f;
			FrameMiddleColour = new Vector3(0.2f, 0.12f, 0.25f) * 0.7f;
			break;
		case HUDPIECTYPE.HeroSouls:
			MiddleColor = ColourData.HeroSoulBlue * 0.8f;
			FrameColour = ColourData.HeroSoulBlue * 1f;
			FrameMiddleColour = ColourData.HeroSoulBlue * 0.3f;
			break;
		default:
			MiddleColor = new Vector3(1f, 1f, 1f);
			FrameColour = new Vector3(1f, 1f, 1f);
			FrameMiddleColour = new Vector3(1f, 1f, 1f);
			break;
		}
	}
}
