using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.VillageData;

internal class LayerZero
{
	internal static void SetUpLayerZero()
	{
		List<GameObject> list = new List<GameObject>();
		GameObject frontGround = GetFrontGround();
		frontGround.vLocation = new Vector2(0f, 19f);
		list.Add(frontGround);
	}

	internal static AnimatedGameObject GetCampFire()
	{
		AnimatedGameObject animatedGameObject = new AnimatedGameObject();
		animatedGameObject.vLocation = new Vector2(0f, 0f);
		animatedGameObject.DrawRect = new Rectangle(56, 17, 23, 23);
		animatedGameObject.SetUpAnimation(animatedGameObject.DrawRect, 4, StartOnRandomFrame: true, 0.2f, 0.2f, Game1.Rnd);
		return animatedGameObject;
	}

	internal static GameObject GetFrontGround()
	{
		AnimatedGameObject animatedGameObject = new AnimatedGameObject();
		animatedGameObject.DrawRect = new Rectangle(0, 245, 512, 21);
		animatedGameObject.SetUpAnimation(animatedGameObject.DrawRect, 2, StartOnRandomFrame: true, 0.2f, 0.2f, Game1.Rnd);
		return animatedGameObject;
	}

	internal static Vector2 GetFireFlySpawn()
	{
		return new Vector2(Game1.Rnd.Next(-151, 151), Game1.Rnd.Next(-113, 0));
	}

	internal static Vector2 GetFireFlyForTunnelOfTimeSpawn()
	{
		return new Vector2(Game1.Rnd.Next(-3520, -3515), Game1.Rnd.Next(-70, -50));
	}

	internal static Vector2 GetGreenStarSpawn()
	{
		return new Vector2(Game1.Rnd.Next(-((int)Math.Round(Sengine.ReferenceScreenRes.X) * 10), (int)Math.Round(Sengine.ReferenceScreenRes.X) * 3), Game1.Rnd.Next(-1000, -500));
	}

	internal static Vector2 GetBlueStarSpawn()
	{
		return new Vector2(Game1.Rnd.Next(-(int)Math.Round(Sengine.ReferenceScreenRes.X) * 5, (int)Math.Round(Sengine.ReferenceScreenRes.X) * 5), Game1.Rnd.Next(-3000, -300));
	}

	internal static Vector2 GetStarSpawn()
	{
		return new Vector2(Game1.Rnd.Next(-(int)Math.Round(Sengine.ReferenceScreenRes.X) * 15, (int)Math.Round(Sengine.ReferenceScreenRes.X) * 13), Game1.Rnd.Next(-12000, -700));
	}
}
