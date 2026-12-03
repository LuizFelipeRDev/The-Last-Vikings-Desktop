using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Boats;

internal class DecoData
{
	internal static Rectangle GetDrawRectForDeco(DecoType decotype)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (decotype)
		{
		case DecoType.ShieldBlue:
			result = new Rectangle(133, 901, 19, 18);
			break;
		case DecoType.GreenShield:
			result = new Rectangle(153, 901, 19, 18);
			break;
		case DecoType.BrightGreenShield:
			result = new Rectangle(19, 771, 18, 18);
			break;
		case DecoType.DullYellowShield:
			result = new Rectangle(0, 771, 18, 18);
			break;
		case DecoType.Skull1:
			result = new Rectangle(318, 864, 17, 14);
			break;
		case DecoType.Skull2:
			result = new Rectangle(315, 879, 21, 14);
			break;
		case DecoType.RedWhiteShield:
			result = new Rectangle(133, 882, 19, 18);
			break;
		case DecoType.RedBlackShield:
			result = new Rectangle(153, 882, 19, 18);
			break;
		case DecoType.GoldenAxe:
			result = new Rectangle(336, 851, 33, 19);
			break;
		case DecoType.BlueCrossShield:
			result = new Rectangle(133, 863, 19, 18);
			break;
		case DecoType.RedCrossShield:
			result = new Rectangle(153, 863, 19, 18);
			break;
		case DecoType.YellowBlackShield:
			result = new Rectangle(434, 580, 19, 18);
			break;
		case DecoType.YellowTrident:
			result = new Rectangle(454, 562, 36, 36);
			break;
		case DecoType.GoldenClaw:
			result = new Rectangle(165, 845, 11, 17);
			break;
		case DecoType.Harpoon:
			result = new Rectangle(551, 576, 18, 20);
			break;
		case DecoType.SnakeBanner1:
			result = new Rectangle(198, 1003, 16, 19);
			break;
		case DecoType.SnakeBanner2:
			result = new Rectangle(215, 1003, 16, 19);
			break;
		case DecoType.GriffinShield:
			result = new Rectangle(491, 575, 21, 21);
			break;
		case DecoType.GriffinTrident:
			result = new Rectangle(513, 557, 37, 39);
			break;
		}
		return result;
	}

	internal static int GetTrimForDeco(DecoType decotype, BoatType boattype)
	{
		int result = 0;
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			result = -4;
			break;
		case BoatType.SecondBoat:
			result = -2;
			break;
		}
		return result;
	}
}
