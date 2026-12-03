using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.IdleGame;

internal class ObjectSpawner
{
	internal static Vector2 GetObjectPosition()
	{
		Vector2 zero = Vector2.Zero;
		bool flag = false;
		MenuState targetscreen = MenuState.None;
		int num = 8;
		switch (Game1.Rnd.Next(0, 8))
		{
		case 0:
			targetscreen = MenuState.CampFire;
			break;
		case 1:
			targetscreen = MenuState.BoatYard;
			break;
		case 2:
			targetscreen = MenuState.Options;
			break;
		case 3:
			targetscreen = MenuState.Pier;
			break;
		case 4:
			targetscreen = MenuState.Recruitment;
			break;
		case 5:
			targetscreen = MenuState.CampFire;
			break;
		case 6:
			targetscreen = MenuState.TownHub;
			break;
		case 7:
			targetscreen = MenuState.Vault;
			break;
		}
		zero = ScreenOriginData.GetScreenOriginForThisScreenType(targetscreen);
		zero.X += MathStuff.getRandomFloat(-480f, 480f, Game1.Rnd);
		return zero;
	}
}
