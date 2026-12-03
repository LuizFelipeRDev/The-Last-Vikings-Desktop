using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Audio;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.WaterSplashSystem;

internal class WaterSplashManagerWorld
{
	private List<WaterSplash> m_WaterSplashList;

	private const int m_MaxWaterSplashes = 256;

	private int m_CurrentIndex;

	private static WaterSplashManagerWorld m_Instance = new WaterSplashManagerWorld();

	public static WaterSplashManagerWorld Singleton => m_Instance;

	public WaterSplashManagerWorld()
	{
		m_WaterSplashList = new List<WaterSplash>();
		for (int i = 0; i < 256; i++)
		{
			m_WaterSplashList.Add(new WaterSplash());
		}
	}

	public void Reset()
	{
		m_CurrentIndex = 0;
	}

	public WaterSplash CreateWaterSplash(Vector2 location)
	{
		if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame != Game1.IsPlayingLandBattle)
		{
			if (m_CurrentIndex < 256)
			{
				WaterSplash waterSplash = m_WaterSplashList[m_CurrentIndex];
				waterSplash.vLocation = location;
				waterSplash.SetUpWaterSplash();
				m_CurrentIndex++;
				SoundEffectsManager.PlaySPlashSoundEffect();
				return waterSplash;
			}
			WaterSplash waterSplash2 = new WaterSplash();
			waterSplash2.vLocation = location;
			waterSplash2.SetUpWaterSplash();
			m_WaterSplashList.Add(waterSplash2);
			m_CurrentIndex++;
			SoundEffectsManager.PlaySPlashSoundEffect();
			return waterSplash2;
		}
		return null;
	}

	private void DeleteWaterSplash(int deletedIndex)
	{
		if (m_CurrentIndex > 0 && deletedIndex < m_CurrentIndex)
		{
			m_CurrentIndex--;
			WaterSplash value = m_WaterSplashList[deletedIndex];
			m_WaterSplashList[deletedIndex] = m_WaterSplashList[m_CurrentIndex];
			m_WaterSplashList[m_CurrentIndex] = value;
		}
	}

	public void UpdateWaterSplashManager(float deltaTime)
	{
		int num = 0;
		while (num < m_CurrentIndex)
		{
			m_WaterSplashList[num].UpdateWaterSplash(deltaTime);
			if (m_WaterSplashList[num].IsDead())
			{
				DeleteWaterSplash(num);
			}
			else
			{
				num++;
			}
		}
	}

	public void DrawWaterSplashManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			m_WaterSplashList[i].DrawWaterSplash(pointspritebatch);
		}
	}
}
