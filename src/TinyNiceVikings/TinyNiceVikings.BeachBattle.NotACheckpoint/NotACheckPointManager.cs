using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.BeachBattle.NotACheckpoint;

internal class NotACheckPointManager
{
	public bool Active;

	private bool TutorialIsActive;

	private NotAcheckpointRune rune;

	private TutorialForFirstBeach tutorials;

	private bool BoatHasReached;

	public NotACheckPointManager(TownName townnameUnderAttack, bool ColoIsHere, Player player)
	{
		BoatHasReached = false;
		TutorialIsActive = false;
		if (!CheckPoints.IsThisAcheckPoint((int)townnameUnderAttack, WaveWrapManager.CurrentWave))
		{
			Active = true;
			if (!ColoIsHere && !player.stats.NEWTUTORIALS_Shown[17])
			{
				tutorials = new TutorialForFirstBeach();
				TutorialIsActive = true;
			}
			rune = new NotAcheckpointRune();
		}
	}

	public void UpdateNotACheckPointManager(ref float DeltaTime, Player player, bool BoatHassArrived)
	{
		if (!Active)
		{
			return;
		}
		if (TutorialIsActive)
		{
			bool flag = false;
			if (!BoatHasReached)
			{
				BoatHasReached = BoatHassArrived;
			}
			else
			{
				flag = tutorials.UpdateTutorialForFirstBeach(DeltaTime, player);
			}
			DeltaTime = 0f;
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
			if (flag)
			{
				TutorialIsActive = false;
				player.stats.SetNewTutorialsShown(NEWTUTORIALS.ShownTownIsNotACHECKPOINT);
			}
		}
		rune.UpdateNotAcheckpointRune(DeltaTime);
	}

	public void DrawNotACheckPointManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			rune.DrawNotAcheckpointRune(pointspritebatch);
		}
	}

	public void PostDrawNotACheckpoint(SpriteBatch pointspritebatch)
	{
		if (Active && TutorialIsActive)
		{
			tutorials.DrawTutorialForFirstBeach(pointspritebatch);
		}
	}
}
