using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.VillageData;

internal class SkyLayer
{
	internal static GameObject GetSky()
	{
		GameObject gameObject = new GameObject();
		gameObject.DrawRect = new Rectangle(0, 411, 64, 512);
		return gameObject;
	}
}
