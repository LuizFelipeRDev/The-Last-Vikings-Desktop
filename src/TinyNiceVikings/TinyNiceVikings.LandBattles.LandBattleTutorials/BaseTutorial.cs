using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.LandBattles.BattleStart;
using TinyNiceVikings.LandBattles.SiegeTower;
using TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

namespace TinyNiceVikings.LandBattles.LandBattleTutorials;

internal class BaseTutorial
{
	private ValkyrieWithTextBox valkyriewithtextbox;

	private float Timer;

	private int LineNumber;

	private float PauseForBlock;

	private bool isOnLastLine;

	private bool Exiting;

	private bool IsSecondPart;

	private float SpecialTimer;

	public BaseTutorial(Player player, bool _IsSecondPart = false)
	{
		IsSecondPart = _IsSecondPart;
		Vector2 targetPosition = new Vector2(700f, 450f);
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleEnemyArmyAppeared)
		{
			targetPosition = new Vector2(700f, 520f);
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo)
		{
			targetPosition = new Vector2(800f, 600f);
		}
		isOnLastLine = false;
		bool longerText = false;
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownPlayerHowToPlayLandBattle && IsSecondPart)
		{
			longerText = true;
			targetPosition = new Vector2(700f, 590f);
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains)
		{
			targetPosition = new Vector2(700f, 768f - 318f * Sengine.ScreenRationReductionMultiplier.Y);
		}
		valkyriewithtextbox = new ValkyrieWithTextBox(GetLine(player), new Vector2(1200f, -100f), targetPosition, SpeechDirection.LEFT, Vector2.Zero, longerText);
		valkyriewithtextbox.BlockUpdate = true;
		PauseForBlock = 0.8f;
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
		{
			BattleButton_Obj.BlockTapper = true;
		}
	}

	public bool UpdateBaseTutorial(ref float DeltaTime, Player player, bool BlockExit = false, bool ForceExit = false)
	{
		bool result = false;
		if (Timer < PauseForBlock && valkyriewithtextbox.BlockUpdate)
		{
			Timer += DeltaTime;
			if (Timer >= PauseForBlock)
			{
				valkyriewithtextbox.BlockUpdate = false;
			}
		}
		else
		{
			bool flag = true;
			if (valkyriewithtextbox.UpdateValkyrieWithTextBox(DeltaTime) && Exiting)
			{
				result = true;
			}
			if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains)
			{
				flag = false;
				if (BarManager.HasAddedChain_UsedForTutorial)
				{
					Exiting = true;
					if (!BlockExit)
					{
						valkyriewithtextbox.FlyOff();
						landBattkleTutorialManager.BlockRunTimer_ForEndlessnessForTutorial = false;
					}
				}
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton)
			{
				if (isOnLastLine && !Exiting)
				{
					if (landBattkleTutorialManager.SpecialAttackIconWasJustTapped && !Exiting)
					{
						Exiting = true;
						valkyriewithtextbox.FlyOff();
					}
				}
				else
				{
					CheckStringUpdateForNewLine(player, BlockExit: true);
				}
			}
			else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped)
			{
				if (valkyriewithtextbox.AutoCompletText())
				{
					if (isOnLastLine && !Exiting)
					{
						if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
						{
							BattleButton_Obj.BlockTapper = false;
						}
						Exiting = true;
						if (!BlockExit)
						{
							valkyriewithtextbox.FlyOff();
						}
					}
					else if (!isOnLastLine)
					{
						valkyriewithtextbox.SetNewText(GetLine(player), SpeechDirection.LEFT);
					}
				}
				player.inputmap.ConsumBackButton();
			}
			if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownPlayerHowToPlayLandBattle && IsSecondPart)
			{
				if (valkyriewithtextbox.IsTextComplete())
				{
					landBattkleTutorialManager.BlockRowBarFromScrolling = false;
					SpecialTimer += DeltaTime;
					if (SpecialTimer > 0.2f)
					{
						flag = false;
					}
				}
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton)
			{
				flag = (landBattkleTutorialManager.ShowFlashingManaBar ? true : false);
			}
			if (flag)
			{
				player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
				player.inputmap.ConsumBackButton();
			}
		}
		if (ForceExit)
		{
			Exiting = true;
			valkyriewithtextbox.FlyOff();
		}
		return result;
	}

	public void CheckStringUpdateForNewLine(Player player, bool BlockExit = false)
	{
		if (!(player.player.touchinput.MultiTouchTapArray[0].X >= 0f) && !player.inputmap.BackTapped)
		{
			return;
		}
		if (valkyriewithtextbox.AutoCompletText())
		{
			if (isOnLastLine && !Exiting && !BlockExit)
			{
				Exiting = true;
				if (!BlockExit)
				{
					valkyriewithtextbox.FlyOff();
				}
			}
			else if (!isOnLastLine)
			{
				valkyriewithtextbox.SetNewText(GetLine(player), SpeechDirection.LEFT);
			}
		}
		player.inputmap.ConsumBackButton();
	}

	public void DrawBaseTutorial(SpriteBatch pointspritebatch)
	{
		valkyriewithtextbox.DrawValkyrieWithTextBox(pointspritebatch);
	}

	private string GetLine(Player player)
	{
		string result = " ";
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownPlayerHowToPlayLandBattle)
		{
			if (IsSecondPart)
			{
				if (LineNumber == 0)
				{
					result = Localization.GetText(885);
					isOnLastLine = true;
				}
			}
			else if (LineNumber == 0)
			{
				result = Localization.GetText(886);
				isOnLastLine = true;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleEnemyArmyAppeared)
		{
			if (LineNumber == 0)
			{
				result = Localization.GetText(887);
				isOnLastLine = true;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleFirstBattleIsWon)
		{
			switch (LineNumber)
			{
			case 0:
				result = Localization.GetText(888);
				break;
			case 1:
				isOnLastLine = true;
				result = Localization.GetText(889);
				break;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
		{
			switch (LineNumber)
			{
			case 0:
				result = ((player.stats.LandBattlesWon != 0) ? Localization.GetText(891) : Localization.GetText(890));
				isOnLastLine = true;
				break;
			case 1:
				isOnLastLine = true;
				break;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains)
		{
			if (LineNumber == 0)
			{
				result = Localization.GetText(892);
				isOnLastLine = true;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton)
		{
			switch (LineNumber)
			{
			case 0:
				result = Localization.GetText(893);
				landBattkleTutorialManager.BlockFiringProjectiles_AndDoNotStartBattle = true;
				landBattkleTutorialManager.ShowFlashingManaBar = true;
				break;
			case 1:
				result = Localization.GetText(894);
				landBattkleTutorialManager.ShowFlashingManaBar = false;
				landBattkleTutorialManager.ShowTapIconHintForSpecialAttackButtons = true;
				landBattkleTutorialManager.BlockSpecialAttackButton = false;
				isOnLastLine = true;
				break;
			}
		}
		else
		{
			switch (LineNumber)
			{
			case 0:
				result = Localization.GetText(895);
				break;
			case 1:
				result = Localization.GetText(896);
				break;
			case 2:
				result = Localization.GetText(897);
				break;
			case 3:
				result = Localization.GetText(898);
				isOnLastLine = true;
				SiegeTowerManager.BlockLandBattleRaidButton = false;
				break;
			}
		}
		LineNumber++;
		return result;
	}
}
