using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle.BeachEnvironment;

internal class BeachSkyData
{
	internal static Vector3 GetSkyColour(TownName townname)
	{
		Vector3 zero = Vector3.Zero;
		GetRandomColour.GetRandomBrightColour(ref zero.X, ref zero.Y, ref zero.Z, Game1.Rnd);
		return zero;
	}

	internal static SkyType GetSky(TownName townname)
	{
		SkyType skyType = SkyType.Sky01;
		if (townname < TownName.England21)
		{
			return (SkyType)((int)townname % 3);
		}
		return (SkyType)((int)townname % 4);
	}
}
