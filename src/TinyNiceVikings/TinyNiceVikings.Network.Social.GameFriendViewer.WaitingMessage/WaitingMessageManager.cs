using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.WaitingMessage;

internal class WaitingMessageManager
{
	private Waiter waiter;

	private GameObject infotextobj;

	private string InfoText;

	private LerpHandler_Float lerper;

	private bool Exiting;

	public bool ErrorHappened;

	private float ErrorTimer;

	private ValkyrieWithTextBox valkyriewithtext;

	private bool FoundEnemy;

	public bool IsWaiting;

	private static GameObject BoxFrame;

	private static Vector2 FrameSize;

	public WaitingMessageManager(string FriendName, bool IsRandomOpponent)
	{
		if (BoxFrame == null)
		{
			BoxFrame = new GameObject();
			BoxFrame.SetAllColours(ColourData.StandardDarkBGCenter);
			BoxFrame.vLocation = new Vector2(0f, 30f);
			BoxFrame.DrawRect = Game1.WHitePixelRect;
			BoxFrame.SetDrawOriginToCentre();
			FrameSize = new Vector2(1024f, 150f);
		}
		Exiting = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		infotextobj = new GameObject();
		infotextobj.vLocation = new Vector2(512f, 300f);
		infotextobj.scale = AssetContainer.TextScaleFour;
		infotextobj.SetAllColours(ColourData.GoldTextColour);
		waiter = new Waiter();
		if (IsRandomOpponent)
		{
			InfoText = Localization.GetText(1248);
		}
		else
		{
			InfoText = string.Format(Localization.GetText(1249), FriendName);
		}
		FoundEnemy = false;
		IsWaiting = true;
	}

	public void EnemyIsRetrieved()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		IsWaiting = false;
		FoundEnemy = true;
		valkyriewithtext = new ValkyrieWithTextBox(Localization.GetText(1250), new Vector2(-100f, -100f), new Vector2(300f, 500f), SpeechDirection.RIGHT, new Vector2(100f, 10f));
	}

	public void DisplayError(ServerRequestErrorType error)
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		IsWaiting = false;
		ErrorHappened = true;
		string text = " ";
		text = ((!SpringCommManager.Singleton.ConnectedToServer) ? Localization.GetText(1252) : Localization.GetText(1251));
		valkyriewithtext = new ValkyrieWithTextBox(text, new Vector2(-100f, -100f), new Vector2(300f, 500f), SpeechDirection.RIGHT, new Vector2(100f, 10f));
	}

	public void Exit()
	{
		if (!Exiting)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			Exiting = true;
		}
	}

	public bool UpdateWaitingMessageManager(float DeltaTime, Player player)
	{
		bool result = false;
		waiter.UpdateWaiter(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		if (ErrorHappened || FoundEnemy)
		{
			ErrorTimer += DeltaTime;
			if ((player.player.touchinput.MultiTouchTapArray[0].X > 0f || player.inputmap.BackTapped) && ErrorTimer > 0.6f)
			{
				player.inputmap.ConsumBackButton();
				result = true;
			}
			valkyriewithtext.UpdateValkyrieWithTextBox(DeltaTime);
		}
		return result;
	}

	public void DrawWaitingMessageManager(SpriteBatch pointspritebatch)
	{
		if (ErrorHappened || FoundEnemy)
		{
			valkyriewithtext.DrawValkyrieWithTextBox(pointspritebatch);
		}
		Vector2 vector = new Vector2(lerper.Value, 0f);
		BoxFrame.Draw(pointspritebatch, AssetContainer.SpriteSheet, infotextobj.vLocation + vector, FrameSize);
		TextFunctions.DrawJustifiedText(InfoText, infotextobj.scale, infotextobj.vLocation + vector, infotextobj.GetColour(), infotextobj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawTextWithDropShadow(waiter.WaitText + waiter.tripledot, infotextobj.scale, infotextobj.vLocation + new Vector2(-100f, 50f) + vector, infotextobj.GetColour(), infotextobj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
