using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode.Wait;

internal class WaitFriend
{
	internal static bool WaitComplete;

	internal static bool FriendDuplicate;

	internal static bool FriendAddedOK;

	internal static bool FriendAddError;

	internal static bool FriendDIDNOTEXIST;

	internal static string FriendName;

	public Vector2 Offset;

	private LerpHandler_Float lerper;

	public bool ScreenIsActive;

	private float TimeOutTimer;

	private WaitingText waittext;

	private bool Exiting = false;

	private bool ThisCodeWasAlreadyInTheFriendsList;

	private string ExistinCodeFriendName;

	public WaitFriend()
	{
		waittext = new WaitingText();
		ScreenIsActive = false;
		Offset = Vector2.Zero;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 0f, 3f);
		ScreenIsActive = false;
	}

	public void StartHunting(string userCode, Player player)
	{
		Exiting = false;
		ScreenIsActive = true;
		WaitComplete = false;
		FriendDuplicate = false;
		FriendAddedOK = false;
		FriendAddError = false;
		FriendDIDNOTEXIST = false;
		FriendName = "";
		TimeOutTimer = 0f;
		waittext.SetSearching();
		ThisCodeWasAlreadyInTheFriendsList = false;
		int num = player.friendslist.FindIndexOfThisFrindCode(userCode);
		if (num > -1 && player.friendslist.friends[num].socials.Count > 1)
		{
			ThisCodeWasAlreadyInTheFriendsList = true;
			ExistinCodeFriendName = player.friendslist.friends[num].CurrentDisplayName;
			if (string.IsNullOrEmpty(ExistinCodeFriendName))
			{
				ThisCodeWasAlreadyInTheFriendsList = false;
			}
		}
		if (!ThisCodeWasAlreadyInTheFriendsList)
		{
			player.friendslist.TryToGetFriendFromServerWithFriendCode(player, userCode);
		}
		else
		{
			waittext.SetAlreadyExistingFriend(ExistinCodeFriendName);
		}
		lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
		Offset = new Vector2(0f, 0f);
	}

	public bool UpdateWaitFriend(Player player, float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		if (Offset.X > 0f)
		{
			Offset.X = 0f;
		}
		if (WaitComplete)
		{
			WaitComplete = false;
			if (FriendAddError)
			{
				if (FriendDIDNOTEXIST)
				{
					waittext.StopWaiting(CodeResult.UserDidntExist, null);
				}
				else
				{
					waittext.StopWaiting(CodeResult.UnknownError, null);
				}
			}
			else if (FriendDuplicate)
			{
				waittext.StopWaiting(CodeResult.FriendWasDuplicate, FriendName);
			}
			else
			{
				waittext.StopWaiting(CodeResult.FriendAddedOK, FriendName);
			}
		}
		if (!WaitComplete && TimeOutTimer < 5f)
		{
			TimeOutTimer += DeltaTime;
			if (TimeOutTimer >= 5f)
			{
				waittext.StopWaiting(CodeResult.TimeOut, null);
			}
		}
		if (waittext.UpdateWaitingText(DeltaTime, player) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 100f, 3f);
			waittext.StartExit();
		}
		if (Exiting)
		{
			if (lerper.TargetValue < 0f)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 100f, 3f);
			}
			if (lerper.Value > 0f)
			{
				ScreenIsActive = false;
				result = true;
			}
		}
		return result;
	}

	public void DrawWaitFriend(SpriteBatch pointspritebatch)
	{
		if (ScreenIsActive)
		{
			Vector2 offset = new Vector2(lerper.Value + 1024f, 0f);
			waittext.DrawWaitingText(offset, pointspritebatch);
		}
	}
}
