using Microsoft.Xna.Framework;
using SEngine.Localization;

namespace TinyNiceVikings.Boats;

internal class BoatData
{
	internal static BoatType GetNextBoatUnlocked(BoatType currentboat)
	{
		BoatType boatType = currentboat + 1;
		if (boatType == BoatType.BlackHand)
		{
			boatType = BoatType.None;
		}
		return boatType;
	}

	internal static Rectangle GetBoatMiniPortrat(BoatType boattype)
	{
		Rectangle result = new Rectangle(0, 0, 100, 100);
		switch (boattype)
		{
		case BoatType.SecondBoat:
			result = new Rectangle(0, 0, 33, 28);
			break;
		case BoatType.ThirdBoat:
			result = new Rectangle(34, 0, 39, 28);
			break;
		case BoatType.FourthBoat:
			result = new Rectangle(74, 0, 35, 28);
			break;
		case BoatType.FifthBoat:
			result = new Rectangle(110, 0, 34, 28);
			break;
		case BoatType.SixthBoat:
			result = new Rectangle(146, 0, 34, 31);
			break;
		case BoatType.SeventhBoat:
			result = new Rectangle(181, 0, 37, 29);
			break;
		case BoatType.EightBoat:
			result = new Rectangle(219, 0, 72, 28);
			break;
		case BoatType.NinthBoat:
			result = new Rectangle(292, 0, 41, 28);
			break;
		case BoatType.TenthBoat:
			result = new Rectangle(334, 0, 46, 32);
			break;
		case BoatType.EleventhBoat:
			result = new Rectangle(381, 0, 44, 32);
			break;
		case BoatType.TwelfthBoat:
			result = new Rectangle(511, 0, 58, 27);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			result = new Rectangle(426, 0, 39, 29);
			break;
		case BoatType.FourteenthBoat_Griffin:
			result = new Rectangle(466, 0, 44, 31);
			break;
		}
		return result;
	}

	internal static int GetNumberOfSeatVariants(BoatType boattypetocheck)
	{
		return boattypetocheck switch
		{
			BoatType.BasicStartingBoat => 3, 
			BoatType.SecondBoat => 3, 
			BoatType.ThirdBoat => 2, 
			BoatType.FourthBoat => 1, 
			BoatType.FifthBoat => 1, 
			BoatType.SixthBoat => 1, 
			BoatType.SeventhBoat => 1, 
			BoatType.EightBoat => 1, 
			BoatType.NinthBoat => 1, 
			BoatType.TenthBoat => 1, 
			BoatType.EleventhBoat => 1, 
			BoatType.TwelfthBoat => 1, 
			BoatType.ThirteenthBoat_Hydra => 1, 
			BoatType.FourteenthBoat_Griffin => 1, 
			BoatType.BlackHand => 2, 
			_ => 1, 
		};
	}

	internal static Rectangle GetSeatRect(BoatType boattype, int Index)
	{
		return boattype switch
		{
			BoatType.BasicStartingBoat => Index switch
			{
				0 => new Rectangle(132, 979, 32, 14), 
				1 => new Rectangle(132, 994, 32, 14), 
				_ => new Rectangle(132, 1009, 32, 14), 
			}, 
			BoatType.SecondBoat => Index switch
			{
				0 => new Rectangle(132, 979, 32, 14), 
				1 => new Rectangle(132, 994, 32, 14), 
				_ => new Rectangle(132, 1009, 32, 14), 
			}, 
			BoatType.ThirdBoat => (Index != 0) ? new Rectangle(688, 678, 32, 14) : new Rectangle(688, 663, 32, 14), 
			BoatType.FourthBoat => new Rectangle(165, 979, 32, 17), 
			BoatType.FifthBoat => new Rectangle(240, 915, 32, 19), 
			BoatType.SixthBoat => new Rectangle(165, 997, 32, 25), 
			BoatType.SeventhBoat => new Rectangle(198, 979, 32, 23), 
			BoatType.EightBoat => new Rectangle(5, 744, 32, 26), 
			BoatType.NinthBoat => new Rectangle(5, 629, 32, 19), 
			BoatType.TenthBoat => new Rectangle(5, 671, 32, 16), 
			BoatType.EleventhBoat => new Rectangle(5, 649, 32, 21), 
			BoatType.TwelfthBoat => new Rectangle(5, 688, 32, 26), 
			BoatType.ThirteenthBoat_Hydra => new Rectangle(5, 715, 32, 28), 
			BoatType.FourteenthBoat_Griffin => new Rectangle(240, 935, 32, 33), 
			BoatType.BlackHand => new Rectangle(676, 959, 32, 65), 
			_ => new Rectangle(0, 0, 100, 1000), 
		};
	}

	internal static string GetBoatName(BoatType boattype)
	{
		string result = " ";
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			result = Localization.GetText(186);
			break;
		case BoatType.SecondBoat:
			result = Localization.GetText(187);
			break;
		case BoatType.ThirdBoat:
			result = Localization.GetText(188);
			break;
		case BoatType.FourthBoat:
			result = Localization.GetText(189);
			break;
		case BoatType.FifthBoat:
			result = Localization.GetText(190);
			break;
		case BoatType.SixthBoat:
			result = Localization.GetText(191);
			break;
		case BoatType.SeventhBoat:
			result = Localization.GetText(192);
			break;
		case BoatType.EightBoat:
			result = Localization.GetText(193);
			break;
		case BoatType.NinthBoat:
			result = Localization.GetText(194);
			break;
		case BoatType.TenthBoat:
			result = Localization.GetText(195);
			break;
		case BoatType.EleventhBoat:
			result = Localization.GetText(196);
			break;
		case BoatType.TwelfthBoat:
			result = Localization.GetText(197);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			result = Localization.GetText(198);
			break;
		case BoatType.FourteenthBoat_Griffin:
			result = Localization.GetText(199);
			break;
		}
		return result;
	}

	internal static Rectangle GetFireRect(BoatType boattype, Rectangle CurrentDrawRect, BoatPieceType boatpiecetype, out Vector2 OffsetWhenSailIsPuffedOut)
	{
		Rectangle result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height);
		OffsetWhenSailIsPuffedOut = Vector2.Zero;
		if (boatpiecetype == BoatPieceType.Sail)
		{
			switch (boattype)
			{
			case BoatType.BasicStartingBoat:
				result = new Rectangle(12, 947, 37, 53);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(11f, 0f);
				break;
			case BoatType.SecondBoat:
				result = new Rectangle(596, 718, 37, 53);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(11f, 0f);
				break;
			case BoatType.ThirdBoat:
				result = new Rectangle(80, 325, 26, 56);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(16f, 0f);
				break;
			case BoatType.FourthBoat:
				result = new Rectangle(12, 842, 37, 53);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(11f, 0f);
				break;
			case BoatType.FifthBoat:
				result = new Rectangle(508, 469, 42, 64);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(14f, 0f);
				break;
			case BoatType.SixthBoat:
				result = new Rectangle(442, 715, 48, 64);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(13f, 0f);
				break;
			case BoatType.SeventhBoat:
				result = new Rectangle(350, 472, 48, 64);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(13f, 0f);
				break;
			case BoatType.EightBoat:
				result = new Rectangle(346, 397, 93, 29);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(10f, 0f);
				break;
			case BoatType.NinthBoat:
				result = new Rectangle(293, 256, 47, 61);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(13f, 0f);
				break;
			case BoatType.TenthBoat:
				result = new Rectangle(556, 938, 47, 57);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(13f, 0f);
				break;
			case BoatType.EleventhBoat:
				result = new Rectangle(384, 293, 43, 58);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(0f, 0f);
				break;
			case BoatType.TwelfthBoat:
				result = new Rectangle(829, 499, 11, 49);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(10f, 0f);
				break;
			case BoatType.ThirteenthBoat_Hydra:
				result = new Rectangle(655, 480, 50, 62);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(14f, 0f);
				break;
			case BoatType.FourteenthBoat_Griffin:
				result = new Rectangle(56, 441, 72, 83);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(0f, 0f);
				break;
			case BoatType.BlackHand:
				result = new Rectangle(60, 600, 122, 144);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				OffsetWhenSailIsPuffedOut = new Vector2(28f, 0f);
				break;
			}
		}
		if (boatpiecetype == BoatPieceType.Bow)
		{
			switch (boattype)
			{
			case BoatType.BasicStartingBoat:
				result = new Rectangle(158, 964, 20, 10);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.SecondBoat:
				result = new Rectangle(27, 389, 20, 10);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.ThirdBoat:
				result = new Rectangle(663, 679, 17, 8);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.FourthBoat:
				result = new Rectangle(212, 961, 22, 11);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.FifthBoat:
				result = new Rectangle(280, 875, 24, 14);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.SixthBoat:
				result = new Rectangle(213, 890, 30, 16);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.SeventhBoat:
				result = new Rectangle(473, 661, 30, 16);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.EightBoat:
				result = new Rectangle(249, 377, 46, 18);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.NinthBoat:
				result = new Rectangle(641, 353, 25, 14);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.TenthBoat:
				result = new Rectangle(563, 347, 26, 12);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.EleventhBoat:
				result = new Rectangle(639, 417, 32, 16);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.TwelfthBoat:
				result = new Rectangle(769, 618, 30, 15);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.ThirteenthBoat_Hydra:
				result = new Rectangle(675, 621, 21, 19);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.FourteenthBoat_Griffin:
				result = new Rectangle(570, 651, 52, 25);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.BlackHand:
				result = new Rectangle(354, 970, 82, 48);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			}
		}
		if (boatpiecetype == BoatPieceType.Stern)
		{
			switch (boattype)
			{
			case BoatType.BasicStartingBoat:
				result = new Rectangle(137, 964, 20, 10);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.SecondBoat:
				result = new Rectangle(6, 389, 20, 10);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.ThirdBoat:
				result = new Rectangle(645, 679, 17, 8);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.FourthBoat:
				result = new Rectangle(193, 957, 18, 16);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.FifthBoat:
				result = new Rectangle(256, 875, 23, 13);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.SixthBoat:
				result = new Rectangle(184, 890, 28, 19);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.SeventhBoat:
				result = new Rectangle(447, 660, 26, 17);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.EightBoat:
				result = new Rectangle(208, 377, 40, 13);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.NinthBoat:
				result = new Rectangle(615, 353, 25, 14);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.TenthBoat:
				result = new Rectangle(536, 347, 26, 12);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.EleventhBoat:
				result = new Rectangle(613, 417, 25, 16);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.TwelfthBoat:
				result = new Rectangle(731, 624, 37, 16);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.ThirteenthBoat_Hydra:
				result = new Rectangle(647, 621, 25, 23);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.FourteenthBoat_Griffin:
				result = new Rectangle(521, 652, 48, 25);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			case BoatType.BlackHand:
				result = new Rectangle(292, 970, 45, 45);
				result.X -= CurrentDrawRect.X;
				result.Y -= CurrentDrawRect.Y;
				break;
			}
		}
		if (boatpiecetype == BoatPieceType.Seat)
		{
			switch (boattype)
			{
			case BoatType.BasicStartingBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 12);
				break;
			case BoatType.SecondBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 12);
				break;
			case BoatType.ThirdBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 12);
				break;
			case BoatType.FourthBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 15);
				break;
			case BoatType.FifthBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 17);
				break;
			case BoatType.SixthBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 23);
				break;
			case BoatType.SeventhBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 21);
				break;
			case BoatType.EightBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 24);
				break;
			case BoatType.NinthBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 17);
				break;
			case BoatType.TenthBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 14);
				break;
			case BoatType.EleventhBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 19);
				break;
			case BoatType.TwelfthBoat:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 24);
				break;
			case BoatType.ThirteenthBoat_Hydra:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 26);
				break;
			case BoatType.FourteenthBoat_Griffin:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 31);
				break;
			case BoatType.BlackHand:
				result = new Rectangle(0, 0, CurrentDrawRect.Width, CurrentDrawRect.Height - 53);
				break;
			}
		}
		return result;
	}

	internal static Rectangle GetSailRect(BoatType boattype, bool SailIsPuffedOut, ref Vector2 DrawOrigin)
	{
		Rectangle result;
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(0, 920, 65, 104) : new Rectangle(66, 920, 65, 104));
			DrawOrigin.Y = result.Height + 14;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.SecondBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(584, 693, 65, 104) : new Rectangle(650, 693, 65, 104));
			DrawOrigin.Y = result.Height + 14;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.ThirdBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(56, 302, 73, 101) : new Rectangle(130, 302, 73, 101));
			DrawOrigin.Y = result.Height + 14;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.FourthBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(0, 815, 65, 104) : new Rectangle(66, 815, 65, 104));
			DrawOrigin.Y = result.Height + 17;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.FifthBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(492, 439, 78, 117) : new Rectangle(571, 439, 78, 117));
			DrawOrigin.Y = result.Height + 19;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.SixthBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(434, 683, 74, 114) : new Rectangle(509, 683, 74, 114));
			DrawOrigin.Y = result.Height + 25;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.SeventhBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(342, 442, 74, 114) : new Rectangle(417, 442, 74, 114));
			DrawOrigin.Y = result.Height + 23;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.EightBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(342, 364, 130, 74) : new Rectangle(471, 364, 130, 74));
			DrawOrigin.Y = result.Height + 26;
			DrawOrigin.X = (int)(((float)result.Width + 20f) * 0.5f);
			break;
		case BoatType.NinthBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(289, 225, 78, 117) : new Rectangle(210, 225, 78, 117));
			DrawOrigin.Y = result.Height + 19;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.TenthBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(352, 907, 78, 117) : new Rectangle(273, 907, 78, 117));
			DrawOrigin.Y = result.Height + 16;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.EleventhBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(368, 248, 79, 115) : new Rectangle(448, 248, 79, 115));
			DrawOrigin.Y = result.Height + 21;
			DrawOrigin.X = (int)(((float)result.Width + 20f) * 0.5f);
			break;
		case BoatType.TwelfthBoat:
			result = ((!SailIsPuffedOut) ? new Rectangle(798, 478, 79, 93) : new Rectangle(878, 478, 79, 93));
			DrawOrigin.Y = result.Height + 25;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			result = ((!SailIsPuffedOut) ? new Rectangle(650, 455, 73, 116) : new Rectangle(724, 455, 73, 116));
			DrawOrigin.Y = result.Height + 28;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		case BoatType.FourteenthBoat_Griffin:
			result = ((!SailIsPuffedOut) ? new Rectangle(0, 404, 170, 152) : new Rectangle(171, 404, 170, 152));
			DrawOrigin.Y = result.Height + 33;
			DrawOrigin.X = (int)(((float)result.Width + 30f) * 0.5f);
			break;
		case BoatType.BlackHand:
			result = ((!SailIsPuffedOut) ? new Rectangle(38, 557, 197, 240) : new Rectangle(236, 557, 197, 240));
			DrawOrigin.Y = result.Height + 55;
			DrawOrigin.X = (int)((float)result.Width * 0.5f);
			break;
		default:
			result = new Rectangle(0, 0, 100, 1000);
			break;
		}
		return result;
	}

	internal static Rectangle GetBowRect(BoatType boattype)
	{
		return boattype switch
		{
			BoatType.BasicStartingBoat => new Rectangle(158, 920, 27, 58), 
			BoatType.SecondBoat => new Rectangle(27, 345, 28, 58), 
			BoatType.ThirdBoat => new Rectangle(663, 650, 24, 42), 
			BoatType.FourthBoat => new Rectangle(212, 914, 27, 63), 
			BoatType.FifthBoat => new Rectangle(281, 822, 34, 71), 
			BoatType.SixthBoat => new Rectangle(213, 827, 35, 86), 
			BoatType.SeventhBoat => new Rectangle(473, 599, 36, 83), 
			BoatType.EightBoat => new Rectangle(249, 343, 83, 60), 
			BoatType.NinthBoat => new Rectangle(645, 307, 40, 65), 
			BoatType.TenthBoat => new Rectangle(563, 301, 44, 62), 
			BoatType.EleventhBoat => new Rectangle(639, 373, 42, 65), 
			BoatType.TwelfthBoat => new Rectangle(769, 578, 63, 66), 
			BoatType.ThirteenthBoat_Hydra => new Rectangle(673, 572, 43, 77), 
			BoatType.FourteenthBoat_Griffin => new Rectangle(570, 591, 67, 91), 
			BoatType.BlackHand => new Rectangle(709, 870, 136, 154), 
			_ => new Rectangle(0, 0, 100, 1000), 
		};
	}

	internal static Rectangle GetSternRect(BoatType boattype)
	{
		return boattype switch
		{
			BoatType.BasicStartingBoat => new Rectangle(132, 931, 24, 47), 
			BoatType.SecondBoat => new Rectangle(0, 352, 26, 51), 
			BoatType.ThirdBoat => new Rectangle(638, 650, 24, 42), 
			BoatType.FourthBoat => new Rectangle(186, 928, 25, 49), 
			BoatType.FifthBoat => new Rectangle(249, 830, 30, 63), 
			BoatType.SixthBoat => new Rectangle(177, 841, 35, 72), 
			BoatType.SeventhBoat => new Rectangle(434, 606, 38, 76), 
			BoatType.EightBoat => new Rectangle(204, 356, 44, 47), 
			BoatType.NinthBoat => new Rectangle(608, 307, 36, 65), 
			BoatType.TenthBoat => new Rectangle(528, 312, 34, 51), 
			BoatType.EleventhBoat => new Rectangle(604, 373, 34, 65), 
			BoatType.TwelfthBoat => new Rectangle(717, 572, 51, 72), 
			BoatType.ThirteenthBoat_Hydra => new Rectangle(638, 581, 34, 68), 
			BoatType.FourteenthBoat_Griffin => new Rectangle(510, 597, 59, 85), 
			BoatType.BlackHand => new Rectangle(605, 887, 70, 137), 
			_ => new Rectangle(0, 0, 100, 1000), 
		};
	}

	internal static void GetStartingAmmoAndMaxAmmoForBoaty(BoatType boattype, ref int StartingAmmo, ref int MaxAmmo)
	{
		StartingAmmo = 5;
		MaxAmmo = 5;
		MaxAmmo = (int)(10 + boattype);
		if (boattype > BoatType.ThirdBoat)
		{
			StartingAmmo = 10;
		}
		if (boattype <= BoatType.FourthBoat)
		{
		}
	}

	internal static void GetBoatStats(BoatType boattype, ref float Acceleration, ref float Drag, ref float AccelerationApplicationTimer, ref float Startingvelocity)
	{
		Acceleration = 100f;
		Startingvelocity = 250f;
		Drag = 0.1f;
		AccelerationApplicationTimer = 0.5f;
		Acceleration = 100 + 15 * (int)boattype;
		Startingvelocity = 250 - 3 * (int)boattype;
		Drag = 0.1f;
		AccelerationApplicationTimer = 0.5f;
		if (boattype == BoatType.BasicStartingBoat)
		{
			Acceleration = 100f;
			Startingvelocity = 250f;
			Drag = 0.1f;
			AccelerationApplicationTimer = 0.5f;
		}
	}

	internal static bool CheckForOarHole(BoatType boattype)
	{
		return boattype switch
		{
			BoatType.BasicStartingBoat => false, 
			BoatType.SecondBoat => false, 
			BoatType.ThirdBoat => false, 
			BoatType.FourthBoat => false, 
			BoatType.FifthBoat => true, 
			BoatType.SixthBoat => true, 
			BoatType.SeventhBoat => true, 
			BoatType.EightBoat => true, 
			BoatType.NinthBoat => true, 
			BoatType.TenthBoat => false, 
			BoatType.EleventhBoat => true, 
			BoatType.TwelfthBoat => true, 
			BoatType.ThirteenthBoat_Hydra => true, 
			BoatType.FourteenthBoat_Griffin => true, 
			BoatType.BlackHand => false, 
			_ => false, 
		};
	}

	internal static int WaterOffsetFromFrontOfBoat(BoatType boattype)
	{
		return boattype switch
		{
			BoatType.BasicStartingBoat => 0, 
			BoatType.SecondBoat => -12, 
			BoatType.ThirdBoat => 0, 
			BoatType.FourthBoat => -6, 
			BoatType.FifthBoat => -24, 
			BoatType.SixthBoat => -21, 
			BoatType.SeventhBoat => -21, 
			BoatType.EightBoat => -141, 
			BoatType.NinthBoat => -34, 
			BoatType.TenthBoat => -45, 
			BoatType.EleventhBoat => -21, 
			BoatType.TwelfthBoat => -129, 
			BoatType.ThirteenthBoat_Hydra => -66, 
			BoatType.FourteenthBoat_Griffin => -66, 
			BoatType.BlackHand => 0, 
			_ => 0, 
		};
	}
}
