using Microsoft.Xna.Framework;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.Boats;

internal class BoatSeatAddSystem
{
	internal static void AddSeat(Player player, BoatType boattype)
	{
		GpgsMain.PlayerPurchasedNewSeat(boattype);
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int num = 0; num < 2; num++)
			{
				DecoType decoType9 = DecoType.ShieldBlue;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType9 = DecoType.GreenShield;
				}
				Vector2 position9 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position9.X = 0f - position9.X;
				int width9 = BoatData.GetSeatRect(boattype, 0).Width;
				position9.X -= width9 / 4;
				position9.X -= width9 / 2 * num;
				position9.X -= width9 / 2;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position9, decoType9, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		case BoatType.SecondBoat:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int m = 0; m < 2; m++)
			{
				DecoType decoType6 = DecoType.DullYellowShield;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType6 = DecoType.BrightGreenShield;
				}
				Vector2 position6 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position6.X = 0f - position6.X;
				int width6 = BoatData.GetSeatRect(boattype, 0).Width;
				position6.X -= width6 / 4;
				position6.X -= width6 / 2 * m;
				position6.X -= width6 / 2;
				position6.Y -= 2f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position6, decoType6, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		case BoatType.ThirdBoat:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int k = 0; k < 2; k++)
			{
				DecoType decoType3 = DecoType.Skull1;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType3 = DecoType.Skull2;
				}
				Vector2 position3 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position3.X = 0f - position3.X;
				int width3 = BoatData.GetSeatRect(boattype, 0).Width;
				position3.X -= width3 / 2;
				position3.Y -= 3f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position3, decoType3, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		case BoatType.FourthBoat:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int l = 0; l < 2; l++)
			{
				DecoType decoType5 = DecoType.RedWhiteShield;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType5 = DecoType.RedBlackShield;
				}
				Vector2 position5 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position5.X = 0f - position5.X;
				int width5 = BoatData.GetSeatRect(boattype, 0).Width;
				position5.X -= width5 / 4;
				position5.X -= width5 / 2 * l;
				position5.X -= width5 / 2;
				position5.Y -= 4f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position5, decoType5, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		case BoatType.FifthBoat:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt > 1)
			{
				DecoType decoType11 = DecoType.GoldenAxe;
				Vector2 position11 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position11.X = 0f - position11.X;
				int width11 = BoatData.GetSeatRect(boattype, 0).Width;
				position11.X -= width11 / 2;
				position11.Y -= 12f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position11, decoType11, new Vector3(1f, 1f, 1f));
			}
			break;
		case BoatType.SixthBoat:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int n = 0; n < 2; n++)
			{
				DecoType decoType7 = DecoType.BlueCrossShield;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType7 = DecoType.RedCrossShield;
				}
				Vector2 position7 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position7.X = 0f - position7.X;
				int width7 = BoatData.GetSeatRect(boattype, 0).Width;
				position7.X -= width7 / 4;
				position7.X -= width7 / 2 * n;
				position7.X -= width7 / 2;
				position7.Y -= 14f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position7, decoType7, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		case BoatType.SeventhBoat:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int j = 0; j < 2; j++)
			{
				DecoType decoType2 = DecoType.YellowBlackShield;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType2 = DecoType.YellowTrident;
				}
				Vector2 position2 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position2.X = 0f - position2.X;
				int width2 = BoatData.GetSeatRect(boattype, 0).Width;
				position2.X -= width2 / 4;
				position2.X -= width2 / 2 * j;
				position2.X -= width2 / 2;
				position2.Y -= 12f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position2, decoType2, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		case BoatType.EightBoat:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt > 1)
			{
				DecoType decoType10 = DecoType.GoldenClaw;
				Vector2 position10 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position10.X = 0f - position10.X;
				int width10 = BoatData.GetSeatRect(boattype, 0).Width;
				position10.X -= width10 / 2;
				position10.Y -= 13f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position10, decoType10, new Vector3(1f, 1f, 1f));
			}
			break;
		case BoatType.NinthBoat:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			break;
		case BoatType.TenthBoat:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			break;
		case BoatType.EleventhBoat:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt > 1)
			{
				DecoType decoType8 = DecoType.Harpoon;
				Vector2 position8 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position8.X = 0f - position8.X;
				int width8 = BoatData.GetSeatRect(boattype, 0).Width;
				position8.X -= width8 / 2;
				position8.Y -= 9f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position8, decoType8, new Vector3(1f, 1f, 1f));
			}
			break;
		case BoatType.TwelfthBoat:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			break;
		case BoatType.ThirteenthBoat_Hydra:
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt > 1)
			{
				DecoType decoType4 = DecoType.SnakeBanner1;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType4 = DecoType.SnakeBanner2;
				}
				Vector2 position4 = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position4.X = 0f - position4.X;
				int width4 = BoatData.GetSeatRect(boattype, 0).Width;
				position4.X -= width4 / 2;
				position4.Y -= 13f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position4, decoType4, new Vector3(1f, 1f, 1f));
			}
			break;
		case BoatType.FourteenthBoat_Griffin:
		{
			player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt++;
			if (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt <= 1)
			{
				break;
			}
			for (int i = 0; i < 2; i++)
			{
				DecoType decoType = DecoType.GriffinShield;
				if (Game1.Rnd.Next(0, 2) == 0)
				{
					decoType = DecoType.GriffinTrident;
				}
				Vector2 position = new Vector2(BoatData.GetBowRect(boattype).Width + (player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt - 2) * BoatData.GetSeatRect(boattype, 0).Width, -7f);
				position.X = 0f - position.X;
				int width = BoatData.GetSeatRect(boattype, 0).Width;
				position.X -= width / 4;
				position.X -= width / 2 * i;
				position.X -= width / 2;
				position.Y -= 25f;
				player.boatdatamanager.playerboatdata[(int)boattype].AddDecoToThisBoat(position, decoType, new Vector3(1f, 1f, 1f));
			}
			break;
		}
		}
	}
}
