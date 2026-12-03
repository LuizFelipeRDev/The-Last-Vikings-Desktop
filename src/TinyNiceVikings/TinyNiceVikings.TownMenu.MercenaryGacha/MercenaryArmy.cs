using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.AI;
using PixelCharacter.Speech;
using TinyNiceVikings.TownMenu.MercenaryGacha.BoatScene;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.PremiumCurrencyDisplay;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.TownMenu.MercenaryGacha;

internal class MercenaryArmy
{
	private List<AI_HorizontalWalkPause> AIcharacters;

	private Character mainguy;

	public bool TalkingIsDone;

	private bool IsTutorial;

	public int TalkIndexForTutorial;

	private float TalkTimerForTutorial;

	private Vector2 TextOffset;

	public MercenaryArmy(Player player)
	{
		TextOffset = Vector2.Zero;
		IsTutorial = false;
		TalkIndexForTutorial = 0;
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry)
		{
			IsTutorial = true;
		}
		Rectangle rectangle = new Rectangle(1023, 1023, 1, 1);
		AIcharacters = new List<AI_HorizontalWalkPause>();
		for (int i = 0; i < 10; i++)
		{
			Character fullyRandomisedGhost = GetViking.GetFullyRandomisedGhost(SceneData.PixelScale, _UseWorldOffsetDraw: true);
			AIcharacters.Add(new AI_HorizontalWalkPause(fullyRandomisedGhost, -800f, -300f, Game1.Rnd));
		}
		mainguy = GetViking.GetRandomViking(SceneData.PixelScale * 0.01f, useWorldOffsetDraw: true);
		mainguy.vLocation.X = -350f;
		if (player.stats.GachaA_Resource_Opened + player.stats.GachaB_GoldPotion_Opened + player.stats.GachaC_GachaWeaponHero_Opened == 0)
		{
			mainguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.LEFT, AssetContainer.TextBoxTextSize, MercenaryTextData.GetMainStringForBarryFirstUse(0), "XXXXXXXXXXXXXXXXXXXXXXXXXX");
		}
		else
		{
			mainguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.LEFT, AssetContainer.TextBoxTextSize, MercenaryTextData.GetTextForBoatIntro(), "XXXXXXXXXXXXXXXXXXXXXXXXXX");
		}
	}

	public void UpdateMercenaryArmy(float DeltaTime, Vector2 boatPositionInWorldSpace, Player player)
	{
		for (int i = 0; i < AIcharacters.Count; i++)
		{
			AIcharacters[i].Update_AI_HorizontalWalkPause(Game1.Rnd, DeltaTime, enable: true);
		}
		mainguy.vLocation = boatPositionInWorldSpace + new Vector2(-200f, 0f);
		mainguy.vLocation += new Vector2(70f, -230f);
		mainguy.TargetLocation = mainguy.vLocation;
		mainguy.UpdateCharacter(DeltaTime);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry && TalkTimerForTutorial > 0f)
		{
			TalkTimerForTutorial -= DeltaTime;
			if (TalkTimerForTutorial <= 0f)
			{
				mainguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, MercenaryTextData.GetMainStringForBarryFirstUse(TalkIndexForTutorial));
				TextOffset = new Vector2(130f, 40f);
				TalkingIsDone = false;
			}
		}
		if (TalkingIsDone || (!(player.player.touchinput.MultiTouchTapArray[0].X >= 0f) && !player.inputmap.BackTapped))
		{
			return;
		}
		if (!mainguy.personalTextBox.textbox.paragraph.ParagraphIsComplete)
		{
			mainguy.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
			player.player.touchinput.MultiTouchTapArray[0].X = -10000f;
		}
		else if (mainguy.personalTextBox.textbox.paragraph.ParagraphIsComplete)
		{
			TalkingIsDone = true;
			if (TalkIndexForTutorial >= 2)
			{
				CheckTuttorial(player);
			}
		}
		player.inputmap.ConsumBackButton();
	}

	public void StopTalking(Player player)
	{
		mainguy.StopTalkingAndCloseTextBox(instantClose: true);
		CheckTuttorial(player);
	}

	private void CheckTuttorial(Player player)
	{
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry)
		{
			TalkIndexForTutorial++;
			if (TalkIndexForTutorial == 1)
			{
				TalkTimerForTutorial = 1f;
			}
			else if (TalkIndexForTutorial == 2)
			{
				TalkTimerForTutorial = 1.5f;
			}
			else if (TalkIndexForTutorial == 3)
			{
				mainguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, MercenaryTextData.GetMainStringForBarryFirstUse(TalkIndexForTutorial), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
				TalkingIsDone = false;
				PremiumCurrencyDisplayManager.ShowShopHighlightNow();
			}
			else if (TalkIndexForTutorial == 4)
			{
				mainguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, MercenaryTextData.GetMainStringForBarryFirstUse(TalkIndexForTutorial), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
				TalkingIsDone = false;
				PremiumCurrencyDisplayManager.ShowShopHighlightNow(Activate: false);
			}
			else if (TalkIndexForTutorial == 5)
			{
				StopTalking(player);
				TownTutorialManager.DeactivateTutorial(player);
				NewBlackHandManager.ForceActivateBackButtonForTutorial = true;
			}
		}
	}

	public void DrawMercenaryArmy(SpriteBatch pointspritebatch, Vector2 boatPositionInWorldSpace)
	{
		for (int i = 0; i < AIcharacters.Count; i++)
		{
			AIcharacters[i].Draw_AI_HorizontalWalkPause(pointspritebatch, AssetContainer.PeopleSheet, boatPositionInWorldSpace);
		}
	}

	public void PostDrawMercenaryArmy(SpriteBatch pointspritebatch, Vector2 boatPositionInWorldSpace)
	{
		mainguy.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, TextOffset);
	}
}
