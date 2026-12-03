using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency.Layout.equipment;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPageButtons;

internal class WaveButtonSelector
{
	private int MaxStartLevel;

	private PlusButton plusButton;

	private MinusButton minusButton;

	private bool PlusActive;

	private bool MinusActive;

	private int CurrentLevel;

	private bool showingStartingWaveDisplay;

	private GameObject StartingLevelDisplay;

	private HoldRepeater leftholder;

	private HoldRepeater rightholder;

	private EventStaminaBar eventstamina;

	public WaveButtonSelector(Player player, EventHolder eventholder)
	{
		player.evemtstamina.CheckStminaAgainstClock();
		leftholder = new HoldRepeater();
		rightholder = new HoldRepeater();
		MaxStartLevel = player.worldbossstatus.GetMaxWaveReached(CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID);
		if (MaxStartLevel == 0)
		{
			MaxStartLevel = 1;
		}
		plusButton = new PlusButton();
		minusButton = new MinusButton(0);
		float num = 500f;
		minusButton.vLocation = new Vector2(780f, num);
		plusButton.vLocation = new Vector2(900f, num);
		if (MaxStartLevel < 2)
		{
			CurrentLevel = MaxStartLevel;
			SetButtonActivations(PlusIsActive: false, MinusIsActive: false);
		}
		else
		{
			CurrentLevel = MaxStartLevel;
			SetButtonActivations(PlusIsActive: false, MinusIsActive: true);
		}
		if (MaxStartLevel > 1)
		{
			showingStartingWaveDisplay = true;
			StartingLevelDisplay = new GameObject();
			StartingLevelDisplay.SetAllColours(ColourData.GoldTextColour);
			StartingLevelDisplay.SetAlpha(1f);
			StartingLevelDisplay.scale = AssetContainer.TextScaleFour;
			StartingLevelDisplay.vLocation = new Vector2(840f, num - 50f);
		}
		eventstamina = new EventStaminaBar(player, new Vector2(900f, 600f));
		eventholder.StartingWave = CurrentLevel;
	}

	public void SetButtonActivations(bool PlusIsActive, bool MinusIsActive)
	{
		float num = 0.5f;
		if (PlusIsActive)
		{
			plusButton.SetAllColours(1f, 1f, 1f);
			PlusActive = true;
		}
		else
		{
			plusButton.SetAllColours(num, num, num);
			PlusActive = false;
		}
		if (MinusIsActive)
		{
			minusButton.SetAllColours(1f, 1f, 1f);
			MinusActive = true;
		}
		else
		{
			minusButton.SetAllColours(num, num, num);
			MinusActive = false;
		}
	}

	public bool UpdateWaveButtonSelector(Player player, Vector2 Offset, EventHolder eventholder, float DeltaTime)
	{
		bool result = false;
		if (Offset.X == 0f)
		{
			result = eventstamina.UpdateEventStaminaBar(player, DeltaTime);
			bool isHeld = false;
			bool isHeld2 = false;
			if (player.player.touchinput.MultiTouchTouchLocations[0].X >= 0f)
			{
				if (CurrentLevel < MaxStartLevel)
				{
					isHeld = MathStuff.CheckPointCollision(CollisionFromCentre: true, plusButton.vLocation, plusButton.scale, plusButton.DrawRect.Width + 3, (float)(plusButton.DrawRect.Height + 4) * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTouchLocations[0]);
				}
				if (CurrentLevel > 1)
				{
					isHeld2 = MathStuff.CheckPointCollision(CollisionFromCentre: true, minusButton.vLocation, minusButton.scale, minusButton.DrawRect.Width + 3, (float)(minusButton.DrawRect.Height + 4) * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTouchLocations[0]);
				}
			}
			if (leftholder.UpdateHoldRepeater(isHeld, DeltaTime))
			{
				CurrentLevel++;
				if (CurrentLevel == MaxStartLevel)
				{
					SetButtonActivations(PlusIsActive: false, MinusIsActive: true);
				}
				else
				{
					SetButtonActivations(PlusIsActive: true, MinusIsActive: true);
				}
				eventholder.StartingWave = CurrentLevel;
			}
			if (rightholder.UpdateHoldRepeater(isHeld2, DeltaTime))
			{
				CurrentLevel--;
				if (CurrentLevel == 1)
				{
					SetButtonActivations(PlusIsActive: true, MinusIsActive: false);
				}
				else
				{
					SetButtonActivations(PlusIsActive: true, MinusIsActive: true);
				}
				eventholder.StartingWave = CurrentLevel;
			}
		}
		return result;
	}

	public void DrawWaveButtonSelector(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		minusButton.DrawButton(pointspritebatch, Offset);
		plusButton.DrawButton(pointspritebatch, Offset);
		if (showingStartingWaveDisplay)
		{
			TextFunctions.DrawJustifiedText("START ON WAVE " + CurrentLevel, StartingLevelDisplay.scale, StartingLevelDisplay.vLocation + Offset, StartingLevelDisplay.GetColour(), StartingLevelDisplay.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
		eventstamina.DrawEventStaminaBar(pointspritebatch, Offset);
	}
}
