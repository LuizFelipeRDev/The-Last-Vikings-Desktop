using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.LandBattles.BattleBar.ChainIcons;

internal class LanBatChainIconManager
{
	private TargetZone currentChainTarget;

	private ChainIcon[] chainicons;

	public LanBatChainIconManager()
	{
		chainicons = new ChainIcon[3];
		for (int i = 0; i < 3; i++)
		{
			chainicons[i] = new ChainIcon(i);
			chainicons[i].vLocation.X = 980f;
			chainicons[i].vLocation.Y += 150f;
		}
	}

	public bool DoEvent(BarGameplayProgressRecord progressrecord)
	{
		bool result = false;
		if (progressrecord.LastTargetZoneHit != currentChainTarget)
		{
			currentChainTarget = progressrecord.LastTargetZoneHit;
			for (int i = 0; i < chainicons.Length; i++)
			{
				chainicons[i].Reset();
			}
		}
		currentChainTarget = progressrecord.LastTargetZoneHit;
		if (progressrecord.LastTargetZone_TargetZoneChain < 4 && progressrecord.LastTargetZone_TargetZoneChain > 0)
		{
			chainicons[progressrecord.LastTargetZone_TargetZoneChain - 1].Activate(currentChainTarget);
			if (progressrecord.LastTargetZone_TargetZoneChain == 3)
			{
				result = true;
				for (int j = 0; j < chainicons.Length; j++)
				{
					chainicons[j].CompletedChain();
				}
				progressrecord.LastTargetZone_TargetZoneChain = 0;
			}
		}
		return result;
	}

	public void UpdateLanBatChainIconManager(float DeltaTime)
	{
		if (!TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			for (int i = 0; i < chainicons.Length; i++)
			{
				chainicons[i].UpdateChainIcon(DeltaTime);
			}
		}
	}

	public void DrawLanBatChainIconManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (!FlagSettings.BlockNewLandBattleModifierBubbles && !TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			for (int i = 0; i < chainicons.Length; i++)
			{
				chainicons[i].DrawChainIcon(pointspritebatch, Offset);
			}
		}
	}
}
