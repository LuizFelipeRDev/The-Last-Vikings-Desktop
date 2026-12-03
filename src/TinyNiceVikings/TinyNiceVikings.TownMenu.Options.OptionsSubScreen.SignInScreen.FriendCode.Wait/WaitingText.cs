using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode.Wait;

internal class WaitingText : GameObject
{
	private string Text;

	private bool IsWaiting;

	private UITextButton backbutton;

	private LerpHandler_Float lerper;

	private string TextTwo;

	public WaitingText()
	{
		backbutton = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 210f, 210f, 3f);
		scale = AssetContainer.TextScaleFive;
		vLocation = new Vector2(512f, 400f);
		SetSearching();
		IsWaiting = true;
		TextTwo = " ";
	}

	public void SetSearching()
	{
		SetAllColours(ColourData.GoldTextColour);
		Text = Localization.GetText(1669);
		IsWaiting = true;
	}

	public void SetAlreadyExistingFriend(string DisplayName)
	{
		StopWaiting(CodeResult.FriendWasDuplicate, DisplayName);
	}

	public void StopWaiting(CodeResult result, string DisplayNameOfFriend)
	{
		TextTwo = " ";
		if (lerper.TargetValue != 0f)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
		}
		if (result == CodeResult.TimeOut && IsWaiting)
		{
			Text = Localization.GetText(1670);
			TextTwo = Localization.GetText(1671);
		}
		else if (result == CodeResult.FriendAddedOK && IsWaiting)
		{
			IsWaiting = false;
			if (string.IsNullOrEmpty(DisplayNameOfFriend))
			{
				Text = Localization.GetText(1672);
			}
			else
			{
				Text = DisplayNameOfFriend + Localization.GetText(1673);
			}
			SetAllColours(ColourData.MainGreen);
		}
		else if (result == CodeResult.FriendWasDuplicate && IsWaiting)
		{
			IsWaiting = false;
			if (string.IsNullOrEmpty(DisplayNameOfFriend))
			{
				Text = Localization.GetText(1674);
			}
			else
			{
				Text = DisplayNameOfFriend + Localization.GetText(1675);
			}
			SetAllColours(ColourData.MainGreen);
		}
		else if (result == CodeResult.UserDidntExist && IsWaiting)
		{
			IsWaiting = false;
			SetAllColours(ColourData.MainRed);
			Text = Localization.GetText(1676);
		}
		else if (result == CodeResult.UnknownError && IsWaiting)
		{
			IsWaiting = false;
			SetAllColours(ColourData.MainRed);
			Text = DisplayNameOfFriend + Localization.GetText(1677);
		}
	}

	public bool UpdateWaitingText(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
			result = backbutton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
			if (player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				result = true;
			}
		}
		if (IsWaiting)
		{
			AlphaCycle(0.5f, 1f, 0.6f);
		}
		UpdateColours(DeltaTime);
		return result;
	}

	public void StartExit()
	{
		if (lerper.TargetValue < 10f)
		{
			lerper.SetLerp(SetStartingSize: false, 300f, 300f, 3f);
		}
	}

	public void DrawWaitingText(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Text, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(TextTwo, scale, vLocation + Offset + new Vector2(0f, 35f), GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		if (lerper.Value < 200f)
		{
			backbutton.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value));
		}
	}
}
