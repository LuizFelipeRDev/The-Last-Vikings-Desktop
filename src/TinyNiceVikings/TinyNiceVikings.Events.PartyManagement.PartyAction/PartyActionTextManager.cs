using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Events.PartyManagement.PartyAction;

internal class PartyActionTextManager
{
	private ValkyrieWithTextBox valkyriewithtest;

	private float Timer;

	private bool FriendPickerIsActive;

	public PartyActionTextManager(PartyModifyState partymodifystate, Player player, bool OtherPlayerIsFriend, string OtherPlayerDisplayName, string PartyLeaderDisplayName, bool PartyHasMoreThanOneMember, bool HasFacebook)
	{
		valkyriewithtest = new ValkyrieWithTextBox(PartyActionTextGetter.GetValkyrieText(partymodifystate, OtherPlayerIsFriend, OtherPlayerDisplayName, PartyLeaderDisplayName, PartyHasMoreThanOneMember, HasFacebook), new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
	}

	public void Exit()
	{
		valkyriewithtest.FlyOff();
	}

	public void UpdatePartyActionTextManager(float DeltaTime, Player player)
	{
		valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
		if (Timer < 0.5f)
		{
			Timer += DeltaTime;
		}
		else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && player.player.touchinput.MultiTouchTapArray[0].Y < 500f)
		{
			valkyriewithtest.AutoCompletText();
		}
	}

	public void DrawPartyActionTextManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch, Offset);
	}
}
