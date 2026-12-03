using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.TownMenu.Army;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class PopOutVikingManager
{
	private List<PopOutViking> popoutvikings;

	public int GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits;

	public PopOutVikingManager()
	{
		popoutvikings = new List<PopOutViking>();
	}

	public void AddViking(Character viking)
	{
		bool flag = false;
		foreach (PopOutViking popoutviking in popoutvikings)
		{
			if (!flag && !popoutviking.Active)
			{
				GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits++;
				flag = true;
				popoutviking.PopOutNewViking(viking);
			}
		}
		if (!flag)
		{
			PopOutViking popOutViking = new PopOutViking();
			popOutViking.PopOutNewViking(viking);
			GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits++;
			popoutvikings.Add(popOutViking);
		}
	}

	public void UpdatePopOutVikingManager(float DeltaTime, TownArmyManager townarmymanager, Player player)
	{
		foreach (PopOutViking popoutviking in popoutvikings)
		{
			popoutviking.UpdatePopOutViking(DeltaTime, townarmymanager, player, ref GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits);
		}
	}

	public void ClearAllRemainingVikingsOnShopExit(TownArmyManager townarmymanager, Player player)
	{
		foreach (PopOutViking popoutviking in popoutvikings)
		{
			popoutviking.ClearAllActiveVikingsOnExitingShop(townarmymanager, player, ref GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits);
		}
	}

	public void DrawPopOutVikingManager(SpriteBatch pointspritebatch)
	{
		foreach (PopOutViking popoutviking in popoutvikings)
		{
			popoutviking.DrawPopOutViking(pointspritebatch);
		}
	}
}
