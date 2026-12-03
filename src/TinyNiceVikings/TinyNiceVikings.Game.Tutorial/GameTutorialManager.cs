using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.Tutorial.SelectFirstPortToAttack;
using TinyNiceVikings.Game.Tutorial.TeachReloading;
using TinyNiceVikings.Game.Tutorial.TeachShooting;

namespace TinyNiceVikings.Game.Tutorial;

internal class GameTutorialManager
{
	internal static bool PlayerHasLearnedToFire = false;

	private HoldTheButtonTutorial holdbuttontutorial;

	private SelectPortManager selectportmanager;

	internal static bool ForceNew = false;

	private TeachReloadingManager teachreloadingmanager;

	private TeachShootingManager teachshootingmanager;

	public GameTutorialManager()
	{
		if (GameTutorialChecker.TutorialIsActive)
		{
			SetUp();
		}
	}

	private void SetUp()
	{
		ForceNew = false;
		switch (GameTutorialChecker.GameTutorialState)
		{
		case GameTutorialState.TeachRowing:
			holdbuttontutorial = new HoldTheButtonTutorial();
			break;
		case GameTutorialState.SelectFirstPortToBattle:
			selectportmanager = new SelectPortManager();
			break;
		case GameTutorialState.TeachShooting:
			teachshootingmanager = new TeachShootingManager();
			break;
		case GameTutorialState.TeachReloading:
			GameTutorialChecker.TutorialIsActive = true;
			teachreloadingmanager = new TeachReloadingManager();
			break;
		case GameTutorialState.TeachSkipFirstCheckPoint:
			selectportmanager = new SelectPortManager();
			break;
		}
	}

	public void UpdateGameTutorialManager(ref float DeltaTime, RowBarManager rowbuttonmanager, AttackButtonManager attackbuttonmanager, ingame_BoatManager ingameboatmanager, Player player)
	{
		if (ForceNew)
		{
			SetUp();
		}
		switch (GameTutorialChecker.GameTutorialState)
		{
		case GameTutorialState.TeachRowing:
			holdbuttontutorial.UpdateHoldTheButtonTutorial(ref DeltaTime, rowbuttonmanager, ingameboatmanager, player);
			break;
		case GameTutorialState.SelectFirstPortToBattle:
			selectportmanager.UpdateSelectPortManager(ref DeltaTime, player);
			break;
		case GameTutorialState.TeachShooting:
			teachshootingmanager.UpdateTeachShootingManager(ref DeltaTime, attackbuttonmanager, player);
			break;
		case GameTutorialState.TeachReloading:
			teachreloadingmanager.UpdateTeachReloadingManager(ref DeltaTime, player);
			break;
		case GameTutorialState.TeachSkipFirstCheckPoint:
			selectportmanager.UpdateSelectPortManager(ref DeltaTime, player);
			break;
		}
	}

	public void SpecialUpdateForReloadTutorial(ref float DeltaTime, Player player, ref TargetZone targetzonebarlandedon)
	{
		if (GameTutorialChecker.GameTutorialState == GameTutorialState.TeachReloading && teachreloadingmanager != null)
		{
			teachreloadingmanager.SpecialUpdate(ref DeltaTime, player, ref targetzonebarlandedon);
		}
	}

	public void DrawGameTutorialManager(SpriteBatch pointspritebatch)
	{
		switch (GameTutorialChecker.GameTutorialState)
		{
		case GameTutorialState.TeachRowing:
			holdbuttontutorial.DrawHoldTheButtonTutorial(pointspritebatch);
			break;
		case GameTutorialState.SelectFirstPortToBattle:
			if (selectportmanager != null)
			{
				selectportmanager.DrawSelectPortManager(pointspritebatch);
			}
			break;
		case GameTutorialState.TeachShooting:
			teachshootingmanager.DrawTeachShootingManager(pointspritebatch);
			break;
		case GameTutorialState.TeachReloading:
			if (teachreloadingmanager == null)
			{
				SetUp();
			}
			teachreloadingmanager.DrawTeachReloadingManager(pointspritebatch);
			break;
		case GameTutorialState.TeachSkipFirstCheckPoint:
			if (selectportmanager != null)
			{
				selectportmanager.DrawSelectPortManager(pointspritebatch);
			}
			break;
		}
	}
}
