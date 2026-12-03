using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.Game.RowBar.Chain;

internal class ChainManager
{
	private ChainIcon[] ChainIcons;

	public bool FireOffCombo;

	private bool HasJustFailed;

	public ChainManager()
	{
		ChainIcons = new ChainIcon[3];
		for (int i = 0; i < ChainIcons.Length; i++)
		{
			ChainIcons[i] = new ChainIcon(i);
		}
		FireOffCombo = false;
	}

	public void DoBarResult(TargetZone targetzoneresult)
	{
		FireOffCombo = false;
		if (HasJustFailed)
		{
			HasJustFailed = false;
			for (int i = 0; i < ChainIcons.Length; i++)
			{
				ChainIcons[i].Reset();
			}
		}
		if (targetzoneresult == TargetZone.PerfectRow || targetzoneresult == TargetZone.UpgradedNormalRow_NowPerfect)
		{
			bool flag = false;
			for (int j = 0; j < ChainIcons.Length; j++)
			{
				if (!flag && !ChainIcons[j].IsAlreadyLitUp)
				{
					flag = true;
					ChainIcons[j].ActivateThisIcon();
				}
			}
			if (!flag)
			{
				FireOffCombo = true;
				for (int k = 0; k < ChainIcons.Length; k++)
				{
					ChainIcons[k].FireOffCombo();
				}
			}
		}
		else
		{
			for (int l = 0; l < ChainIcons.Length; l++)
			{
				HasJustFailed = true;
				ChainIcons[l].DeactivateThisIcon();
			}
		}
	}

	public void UpdateChainManager(float DeltaTime, TargetZone targetzonebarlandedon)
	{
		if (targetzonebarlandedon != TargetZone.None)
		{
			DoBarResult(targetzonebarlandedon);
		}
		for (int i = 0; i < ChainIcons.Length; i++)
		{
			ChainIcons[i].UpdateChainIcon(DeltaTime);
		}
	}

	public void DrawChainManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < ChainIcons.Length; i++)
		{
			ChainIcons[i].DrawChainIcon(pointspritebatch);
		}
	}
}
