using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class StaminaBar
{
	private StaminaFrame frame;

	private int Capacity;

	public Vector2 Location;

	private GameObject TextObj;

	private string Text;

	public bool HasStamina;

	private int staminacount;

	private List<StaminaFilling> staminafillings;

	private string TimeRemainingString;

	private float HoldTimerForText;

	private bool SHowingDesc;

	private float AlphaCycleMult;

	private bool IsAtMaxStamina;

	public StaminaBar(Player player, int ExtraNiblitsForReveal = 0)
	{
		SetUpStaminaBar(player, ExtraNiblitsForReveal);
	}

	private void SetUpStaminaBar(Player player, int ExtraNiblitsForReveal)
	{
		AlphaCycleMult = 1f;
		SHowingDesc = true;
		float num = 10f;
		staminacount = player.stam.GetCurrentStamina(QuickGet: false);
		HasStamina = staminacount > 0;
		Capacity = player.stam.GetStamcap(QuickGet: false);
		if (staminacount > Capacity)
		{
			IsAtMaxStamina = true;
		}
		Capacity += ExtraNiblitsForReveal;
		int capacity = Capacity;
		if (ExtraNiblitsForReveal == 0)
		{
			if (staminacount > Capacity)
			{
				capacity = staminacount;
			}
		}
		else if (staminacount > Capacity)
		{
			staminacount = Capacity;
		}
		float num2 = (float)capacity * num + 6f;
		frame = new StaminaFrame((int)num2, Capacity, staminacount, num, ExtraNiblitsForReveal);
		Location = new Vector2(0f, -40f);
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.GoldTextColour);
		TextObj.scale = AssetContainer.TextScaleFour;
		Text = Localization.GetText(2096);
		if (ExtraNiblitsForReveal == 0)
		{
			Text = Text + ": " + staminacount + "/" + Capacity + " ";
		}
		if (staminacount == 0 && Stam.MustConnectToTheInternetForStamina)
		{
			Text = Localization.GetText(2097);
		}
		float num3 = SpringFontUtil.MeasureString(Text, AssetContainer.PixelFont).X * TextObj.scale;
		num3 += 6f;
		TextObj.vLocation = new Vector2((num2 + 12f) * -0.5f, -10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextObj.vLocation.X -= num3;
		Location.X = num3 * 0.5f;
		if (!HasStamina && ExtraNiblitsForReveal <= 0)
		{
			TextObj.SetAllColours(ColourData.MainRed);
			frame.SetDisabled();
		}
	}

	public void SetForStaminaBonusScreen(int StaminaGiven)
	{
		frame.SetForStaminaBonusScreen(StaminaGiven);
	}

	public bool UpdateStaminaBar(float DeltaTime, Player player)
	{
		bool result = false;
		if (!HasStamina)
		{
			TextObj.AlphaCycle(0.5f, 1f, 0.5f);
			TextObj.UpdateColours(DeltaTime);
		}
		frame.UpdateStaminaFrame(DeltaTime);
		if (!IsAtMaxStamina)
		{
			result = ManageTimeRemainingString(player, DeltaTime);
		}
		return result;
	}

	private bool ManageTimeRemainingString(Player player, float DeltaTime)
	{
		bool StminaShouldChange = false;
		TimeRemainingString = player.stam.GetNextStaminaString(out StminaShouldChange);
		if (StminaShouldChange)
		{
			player.stam.CheckStminaAgainstClock();
			if (staminacount != player.stam.GetCurrentStamina(QuickGet: true))
			{
				SetUpStaminaBar(player, 0);
			}
			else
			{
				StminaShouldChange = false;
			}
		}
		if (!string.IsNullOrEmpty(TimeRemainingString))
		{
			HoldTimerForText += DeltaTime;
			if (HoldTimerForText > 1.5f && SHowingDesc)
			{
				SHowingDesc = false;
			}
			else if (HoldTimerForText > 4.5f && !SHowingDesc)
			{
				SHowingDesc = true;
				HoldTimerForText = 0f;
			}
			if (SHowingDesc && AlphaCycleMult < 1f)
			{
				AlphaCycleMult += DeltaTime * 7f;
				if (AlphaCycleMult > 1f)
				{
					AlphaCycleMult = 1f;
				}
			}
			else if (!SHowingDesc && AlphaCycleMult > 0f)
			{
				AlphaCycleMult -= DeltaTime * 7f;
				if (AlphaCycleMult < 0f)
				{
					AlphaCycleMult = 0f;
				}
			}
		}
		return StminaShouldChange;
	}

	public void DrawStaminaBar(SpriteBatch pointspritebatch, Vector2 Offset, bool IsOnNewBoatSummary = false)
	{
		frame.DrawStaminaFrame(pointspritebatch, Offset + Location, TextObj.fAlpha);
		if (AlphaCycleMult > 0f || IsOnNewBoatSummary)
		{
			if (IsOnNewBoatSummary)
			{
				AlphaCycleMult = 1f;
			}
			TextFunctions.DrawTextWithDropShadow(Text, TextObj.scale, TextObj.vLocation + Offset + Location, TextObj.GetColour(), TextObj.fAlpha * AlphaCycleMult, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		if (AlphaCycleMult < 1f)
		{
			TextFunctions.DrawTextWithDropShadow(TimeRemainingString, TextObj.scale, TextObj.vLocation + Offset + Location, TextObj.GetColour(), TextObj.fAlpha * (1f - AlphaCycleMult), AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
