using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.LandBattleTutorials;

internal class BattleTutorial
{
	private BaseTutorial tutorialholder;

	private float Timer;

	private bool IsActive;

	public BattleTutorial(Player player)
	{
		tutorialholder = new BaseTutorial(player);
		IsActive = false;
		landBattkleTutorialManager.BlockFiringProjectiles_AndDoNotStartBattle = true;
	}

	public bool UpdateBattleTutorial(ref float DeltaTime, Player player)
	{
		bool flag = false;
		float num = 0.2f;
		if (Timer < num)
		{
			Timer += DeltaTime;
			if (Timer >= num)
			{
				IsActive = true;
			}
		}
		if (IsActive)
		{
			flag = tutorialholder.UpdateBaseTutorial(ref DeltaTime, player);
			if (flag)
			{
				landBattkleTutorialManager.BlockFiringProjectiles_AndDoNotStartBattle = false;
			}
		}
		return flag;
	}

	public void DrawBattleTutorial(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			tutorialholder.DrawBaseTutorial(pointspritebatch);
		}
	}
}
