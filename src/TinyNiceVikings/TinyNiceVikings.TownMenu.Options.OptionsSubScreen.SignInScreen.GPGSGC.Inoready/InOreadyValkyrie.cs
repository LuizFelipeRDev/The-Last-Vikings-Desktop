using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Inoready;

internal class InOreadyValkyrie
{
	private ValkyrieWithTextBox valkyriewithtest;

	private string Service;

	public InOreadyValkyrie()
	{
		Service = " GOOGLE PLAY ";
		valkyriewithtest = new ValkyrieWithTextBox("WOULD YOU LIKE TO SYNC ALL OF YOUR FRIENDS FROM " + Service + ".~~YOUR FRIENDS WILL BE ADDED TO YOUR EXISTING PIXONA CONNECTIONS LIST", new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
	}

	public void StartSynching(bool StartedSynchOK_NoError)
	{
		if (StartedSynchOK_NoError)
		{
			valkyriewithtest.SetNewText("WAITING TO GET FRIENDS FROM " + Service, SpeechDirection.RIGHT);
		}
		else
		{
			valkyriewithtest.SetNewText("THERE HAS BEEN AN ERROR, MAYBE YOU ARENT SIGNED IN TO " + Service + "?", SpeechDirection.RIGHT);
		}
	}

	public void StartGettingFriendsWithPixonaServer(bool ArrayWasLongerThanZero, bool NoNewFriends, bool HadZeroFriendsInFriendsList, bool ListWasNull)
	{
		if (HadZeroFriendsInFriendsList)
		{
			valkyriewithtest.SetNewText("YOU HAVE NO FRIENDS INSIDE YOUR " + Service + " ACCOUNT! DON'T BE DISHEARTENED! I FIND MY REAL LIFE FREINDS ARE A LOT MORE VALUABLE THAN MY DIGITAL ONES ANYWAY!", SpeechDirection.RIGHT);
		}
		else if (NoNewFriends)
		{
			valkyriewithtest.SetNewText("EVERYONE ON " + Service + " IS ALREADY ON YOUR FRIENDS LIST!", SpeechDirection.RIGHT);
		}
		else if (ArrayWasLongerThanZero)
		{
			valkyriewithtest.SetNewText("NEW FRIENDS FOUND, GETTING INFO FROM PIXONA SERVERS!", SpeechDirection.RIGHT);
		}
		else if (ListWasNull)
		{
			valkyriewithtest.SetNewText("YOUR FRIENDS LIST APPEARED TO BE EMPTY, LIKE MY HEART", SpeechDirection.RIGHT);
		}
	}

	public void Exit()
	{
		valkyriewithtest.FlyOff();
	}

	public void UpdateValkyrieWithTextBox(float DeltaTime)
	{
		valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
	}

	public void DrawValkyrieWithTextBox(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch, Offset, UseOscialtorForDraw: false);
	}
}
