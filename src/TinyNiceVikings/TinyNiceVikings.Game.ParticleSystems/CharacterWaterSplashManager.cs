using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class CharacterWaterSplashManager
{
	private const int POOL_SIZE = 10;

	private static CharacterWaterSplashManager instance = null;

	private List<CharacterWaterSplash> waterSplashes;

	private int index;

	public static CharacterWaterSplashManager GetInstance()
	{
		if (instance == null)
		{
			instance = new CharacterWaterSplashManager();
		}
		return instance;
	}

	public CharacterWaterSplashManager()
	{
		index = 0;
		waterSplashes = new List<CharacterWaterSplash>();
		for (int i = 0; i < 10; i++)
		{
			waterSplashes.Add(new CharacterWaterSplash());
		}
	}

	public void SpawnWaterSplash(Vector2 pos)
	{
		int num = 0;
		if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame && Game1.IsPlayingLandBattle)
		{
			return;
		}
		while (num < waterSplashes.Count)
		{
			if (!waterSplashes[index].bActive)
			{
				waterSplashes[index].SpawnWaterSplash(pos);
				index++;
				index %= waterSplashes.Count;
				break;
			}
			num++;
			index++;
			index %= waterSplashes.Count;
		}
	}

	public void UpdateCharacterWaterSplashManager(float DeltaTime)
	{
		foreach (CharacterWaterSplash waterSplash in waterSplashes)
		{
			waterSplash.UpdateCharacterWaterSplash(DeltaTime);
		}
	}

	public void DrawCharacterWaterSplashManager(SpriteBatch pointspritebatch)
	{
		foreach (CharacterWaterSplash waterSplash in waterSplashes)
		{
			waterSplash.DrawCharacterWaterSplash(pointspritebatch);
		}
	}
}
