using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal class RowerOffset
{
	private static Dictionary<BoatType, Vector2> RowerOffsetData = new Dictionary<BoatType, Vector2>
	{
		{
			BoatType.BasicStartingBoat,
			new Vector2(-15f, -35f)
		},
		{
			BoatType.SecondBoat,
			new Vector2(-15f, -35f)
		},
		{
			BoatType.ThirdBoat,
			new Vector2(-15f, -35f)
		},
		{
			BoatType.FourthBoat,
			new Vector2(-15f, -44f)
		},
		{
			BoatType.FifthBoat,
			new Vector2(-15f, -51f)
		},
		{
			BoatType.SixthBoat,
			new Vector2(-15f, -69f)
		},
		{
			BoatType.SeventhBoat,
			new Vector2(-15f, -63f)
		},
		{
			BoatType.EightBoat,
			new Vector2(-15f, -71f)
		},
		{
			BoatType.NinthBoat,
			new Vector2(-15f, -51f)
		},
		{
			BoatType.TenthBoat,
			new Vector2(-15f, -41f)
		},
		{
			BoatType.EleventhBoat,
			new Vector2(-15f, -54f)
		},
		{
			BoatType.TwelfthBoat,
			new Vector2(-15f, -71f)
		},
		{
			BoatType.ThirteenthBoat_Hydra,
			new Vector2(-15f, -79f)
		},
		{
			BoatType.FourteenthBoat_Griffin,
			new Vector2(-15f, -96f)
		}
	};

	private static Dictionary<BoatType, float> OarDrawOriginYData = new Dictionary<BoatType, float>
	{
		{
			BoatType.BasicStartingBoat,
			3f
		},
		{
			BoatType.SecondBoat,
			3f
		},
		{
			BoatType.ThirdBoat,
			3f
		},
		{
			BoatType.FourthBoat,
			3f
		},
		{
			BoatType.FifthBoat,
			-6f
		},
		{
			BoatType.SixthBoat,
			-8f
		},
		{
			BoatType.SeventhBoat,
			-7f
		},
		{
			BoatType.EightBoat,
			-8f
		},
		{
			BoatType.NinthBoat,
			-6f
		},
		{
			BoatType.TenthBoat,
			3f
		},
		{
			BoatType.EleventhBoat,
			-6f
		},
		{
			BoatType.TwelfthBoat,
			-8f
		},
		{
			BoatType.ThirteenthBoat_Hydra,
			-9f
		},
		{
			BoatType.FourteenthBoat_Griffin,
			-17f
		}
	};

	public static Vector2 GetRowerOffset(BoatType type)
	{
		return RowerOffsetData[type];
	}

	public static float GetOarDrawOriginY(BoatType type)
	{
		return OarDrawOriginYData[type];
	}
}
