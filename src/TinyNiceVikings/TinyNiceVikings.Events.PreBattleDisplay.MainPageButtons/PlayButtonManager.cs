using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPageButtons;

internal class PlayButtonManager
{
	private UITextButton PlayButton;

	private bool UseBTN;

	private string AlternateString;

	private string AlternateStringTwo;

	private GameObject TextObject;

	private int PageNumber;

	private bool UseStringTwo;

	private bool WaitingToACtivatePlayButton;

	public PlayButtonManager(int Page, Player player)
	{
		AlternateStringTwo = " ";
		AlternateString = " ";
		PageNumber = Page;
		PlayButton = new UITextButton(Localization.GetText(251));
		if (PageNumber == 0)
		{
			AlternateString = Localization.GetText(265);
		}
		UseBTN = false;
		PlayButton.vLocation = new Vector2(874f, 675f);
		AlternateString = " ";
		TextObject = new GameObject();
		TextObject.scale = AssetContainer.TextScaleFour;
		TextObject.SetAllColours(ColourData.MainRed);
		TextObject.vLocation = new Vector2(800f, 675f);
		UseStringTwo = false;
		if (player.evemtstamina.GetCurrentStamina(QuickGet: true) <= 0)
		{
			PlayButton.SetToGreyedOut();
			WaitingToACtivatePlayButton = true;
		}
	}

	public bool UpdatePlayButtonManager(float DeltaTime, Player player, Vector2 Offset, bool SomethingChanged)
	{
		bool flag = false;
		if (SomethingChanged && player.evemtstamina.GetCurrentStamina(QuickGet: true) > 0)
		{
			PlayButton.bActive = true;
		}
		if (PageNumber == 0)
		{
			if (WaitingToACtivatePlayButton && CurrentEventStaticHolder.IsServerTime && CurrentEventStaticHolder.HasCurrentlyActiveEvent && player.evemtstamina.GetCurrentStamina(QuickGet: true) > 0)
			{
				WaitingToACtivatePlayButton = false;
				PlayButton.bActive = true;
			}
			if (CurrentEventStaticHolder.IsServerTime)
			{
				UseBTN = true;
				if (Offset.X == 0f && CurrentEventStaticHolder.HasCurrentlyActiveEvent)
				{
					flag = PlayButton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
				}
			}
			else
			{
				UseBTN = false;
			}
			TextObject.AlphaCycle(0.2f, 1f, 0.7f);
			TextObject.UpdateColours(DeltaTime);
		}
		else if (PageNumber == 1)
		{
			AlternateString = Localization.GetText(266);
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				AlternateStringTwo = TimeUtils.GetDifferenceInTimeAsString(CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).EventStartTime, Game1.timemanager.GetDateTimeNow(out var WasServerTime));
				if (CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).EventStartTime < Game1.timemanager.GetDateTimeNow(out WasServerTime))
				{
					AlternateString = Localization.GetText(267);
					AlternateStringTwo = Localization.GetText(268);
				}
			}
			else
			{
				AlternateString = Localization.GetText(727);
				AlternateStringTwo = Localization.GetText(270);
			}
			UseStringTwo = true;
		}
		if (flag && player.evemtstamina.GetCurrentStamina(QuickGet: false) <= 0)
		{
			flag = false;
		}
		return flag;
	}

	public void DrawPlayButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (UseBTN)
		{
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				PlayButton.DrawButton(pointspritebatch, Offset);
			}
			return;
		}
		Vector2 vector = new Vector2(0f, 0f);
		if (UseStringTwo)
		{
			vector.Y = -15f;
		}
		TextFunctions.DrawJustifiedText(AlternateString, TextObject.scale, TextObject.vLocation + Offset + vector, TextObject.GetColour(), TextObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		if (UseStringTwo)
		{
			vector.Y = 0f - vector.Y;
			TextFunctions.DrawJustifiedText(AlternateStringTwo, TextObject.scale, TextObject.vLocation + Offset + vector, TextObject.GetColour(), TextObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
	}
}
