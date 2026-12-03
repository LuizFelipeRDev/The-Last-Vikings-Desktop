using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;

namespace TinyNiceVikings.LandBattles.LandBattleTutorials;

internal class DoubleTutorial_FirstOne
{
	private enum PARTACTIVE
	{
		FirstPart,
		WaitingForSecondPart,
		SecondPart
	}

	private BaseTutorial howtoplay;

	private PARTACTIVE partactive;

	private float Timer;

	public DoubleTutorial_FirstOne(Player player)
	{
		partactive = PARTACTIVE.FirstPart;
		howtoplay = new BaseTutorial(player);
	}

	public bool UpdateDoubleTutorial_FirstOne(ref float DeltaTime, Player player)
	{
		bool result = false;
		if (partactive == PARTACTIVE.FirstPart)
		{
			if (howtoplay.UpdateBaseTutorial(ref DeltaTime, player))
			{
				partactive = PARTACTIVE.WaitingForSecondPart;
				landBattkleTutorialManager.BlockRowBarScrollingComponentFromScrollingOnToSCreen = false;
			}
		}
		else if (partactive == PARTACTIVE.WaitingForSecondPart)
		{
			Timer += DeltaTime;
			if (Timer > 0.5f)
			{
				partactive = PARTACTIVE.SecondPart;
				howtoplay = new BaseTutorial(player, _IsSecondPart: true);
			}
		}
		else if (partactive == PARTACTIVE.SecondPart)
		{
			result = howtoplay.UpdateBaseTutorial(ref DeltaTime, player, BlockExit: true, CurrentBattleIconStatus.DamageMult > 1f);
		}
		return result;
	}

	public void DrawDoubleTutorial_FirstOne(SpriteBatch pointspritebatch)
	{
		if (partactive == PARTACTIVE.FirstPart || partactive == PARTACTIVE.SecondPart)
		{
			howtoplay.DrawBaseTutorial(pointspritebatch);
		}
	}
}
