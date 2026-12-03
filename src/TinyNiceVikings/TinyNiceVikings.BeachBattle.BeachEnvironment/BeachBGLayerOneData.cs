using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle.BeachEnvironment;

internal class BeachBGLayerOneData
{
	internal static int GetNumberOfItemsForLayerOne(TownName townname)
	{
		return Game1.Rnd.Next(5, 10);
	}

	internal static void SetUpBeahLayerOne(out BeachLayerOneObjecttype ObjectType, out Vector3 ObjectColour, TownName townname)
	{
		ObjectColour = Vector3.Zero;
		ObjectType = BeachLayerOneObjecttype.Tree01;
		BeachLayerOneColour beachLayerOneColour = BeachLayerOneColour.Blue;
		if (townname < TownName.England21)
		{
			ObjectType = (BeachLayerOneObjecttype)((int)townname % 3);
		}
		else
		{
			ObjectType = (BeachLayerOneObjecttype)((int)townname % 94);
		}
		if (((townname < TownName.England6) ? ((int)townname % 2) : ((townname >= TownName.England16) ? ((int)townname % 2) : ((int)townname % 3))) == 0)
		{
			ObjectColour = new Vector3(1f, 0.3f, 0.3f);
		}
	}
}
