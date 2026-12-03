using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.LootVault;

internal class LootVaultTutorialManager
{
	private List<string> tutorialStrings;

	public ValkyrieWithTextBox valkyrieForLootVault;

	public int valkyrieLineNumber;

	private bool IsActive;

	private bool ShowingFirstTime = false;

	private bool Exiting;

	private bool ShowingGhoistVault = false;

	public LootVaultTutorialManager(Player player)
	{
		Exiting = false;
		valkyrieLineNumber = 0;
		ShowingFirstTime = false;
		ShowingGhoistVault = false;
		IsActive = false;
		if (!player.stats.NEWTUTORIALS_Shown[0] && Game1.gamestate == GameState.Menu)
		{
			IsActive = true;
			ShowingFirstTime = true;
		}
		if (player.stats.PVPIsUnlocked && !player.stats.NEWTUTORIALS_Shown[7] && Game1.gamestate == GameState.Menu)
		{
			IsActive = true;
			ShowingGhoistVault = true;
		}
		if (IsActive)
		{
			tutorialStrings = new List<string>();
			if (ShowingFirstTime && !ShowingGhoistVault)
			{
				tutorialStrings.Add(Localization.GetText(2124));
			}
			else if (ShowingGhoistVault && !ShowingFirstTime)
			{
				tutorialStrings.Add(Localization.GetText(2125));
				tutorialStrings.Add(Localization.GetText(2126));
				tutorialStrings.Add(Localization.GetText(2127));
			}
			else if (ShowingFirstTime && ShowingGhoistVault)
			{
				tutorialStrings.Add(Localization.GetText(2128));
				tutorialStrings.Add(Localization.GetText(2129));
				tutorialStrings.Add(Localization.GetText(2127));
			}
			if (tutorialStrings.Count > 0)
			{
				valkyrieForLootVault = new ValkyrieWithTextBox(tutorialStrings[0], new Vector2(-200f, -200f), new Vector2(Sengine.ReferenceScreenRes.X * 0.7f, Sengine.ReferenceScreenRes.Y * 0.5f), SpeechDirection.LEFT, Vector2.Zero);
			}
		}
	}

	public void UpdateLootVaultTutorialManager(float _deltaTime, Player _player)
	{
		if (!IsActive)
		{
			return;
		}
		MenuPositionHandler.BlockMenuDrag = true;
		if (_player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			_player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
			if (!Exiting && valkyrieForLootVault != null)
			{
				if (valkyrieLineNumber >= tutorialStrings.Count)
				{
					if (ShowingFirstTime)
					{
						_player.stats.SetNewTutorialsShown(NEWTUTORIALS.ShownPlayerLootBeachForFirstTime);
					}
					if (ShowingGhoistVault)
					{
						_player.stats.SetNewTutorialsShown(NEWTUTORIALS.LandBattle_ShownGhostVaultIntro);
					}
					if (valkyrieForLootVault != null)
					{
						valkyrieForLootVault.FlyOff();
					}
					Exiting = true;
					_player.SaveThisPlayer();
				}
				else if (valkyrieForLootVault != null && valkyrieForLootVault.AutoCompletText())
				{
					if (valkyrieLineNumber >= tutorialStrings.Count - 1)
					{
						if (ShowingFirstTime)
						{
							_player.stats.SetNewTutorialsShown(NEWTUTORIALS.ShownPlayerLootBeachForFirstTime);
						}
						if (ShowingGhoistVault)
						{
							_player.stats.SetNewTutorialsShown(NEWTUTORIALS.LandBattle_ShownGhostVaultIntro);
						}
						if (valkyrieForLootVault != null)
						{
							valkyrieForLootVault.FlyOff();
						}
						Exiting = true;
						_player.SaveThisPlayer();
					}
					else if (valkyrieLineNumber < tutorialStrings.Count - 1)
					{
						valkyrieForLootVault.SetNewText(tutorialStrings[++valkyrieLineNumber], SpeechDirection.LEFT);
					}
				}
			}
		}
		bool flag = true;
		if (valkyrieForLootVault != null)
		{
			flag = valkyrieForLootVault.UpdateValkyrieWithTextBox(_deltaTime);
		}
		if (flag && Exiting)
		{
			IsActive = false;
			MenuPositionHandler.BlockMenuDrag = false;
		}
		_player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
	}

	public void DrawLootVaultTutorialManager(SpriteBatch _targetSpriteBatch)
	{
		if (IsActive && valkyrieForLootVault != null)
		{
			valkyrieForLootVault.DrawValkyrieWithTextBox(_targetSpriteBatch);
		}
	}
}
