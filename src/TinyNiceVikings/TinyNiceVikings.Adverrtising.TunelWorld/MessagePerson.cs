using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using SpringAdvert;

namespace TinyNiceVikings.Adverrtising.TunelWorld;

internal class MessagePerson
{
	private TextState textstate;

	private Character MainGuy;

	private float Timer;

	private bool IsSpeaking;

	private bool GoldMode;

	public bool WaitingToBringBackOnButtons;

	public MessagePerson(bool goldMode)
	{
		GoldMode = goldMode;
		Rectangle baseRectangle = new Rectangle(654, 947, 15, 14);
		MainGuy = new Character(baseRectangle, Game1.Rnd, 3f, 150f, 3f);
		MainGuy.WillWorldOffsetDraw = true;
		MainGuy.SetTextureToUse(AssetContainer.PeopleSheet);
		MainGuy.WalkSpeed = Game1.Rnd.Next(480, 510);
		MainGuy.vLocation.X = Sengine.WorldOriginandScale.X - 350f;
		MainGuy.vLocation.Y -= 100f;
		MainGuy.TargetLocation = MainGuy.vLocation;
		MainGuy.FacingRightMultiplier = 1f;
		MainGuy.scale = 3f;
		textstate = TextState.None;
	}

	public void VideoComplete()
	{
		Timer = 0f;
		MainGuy.StopTalkingAndCloseTextBox();
		textstate = TextState.VideoOver;
		MainGuy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, MessagePersonVideoCompleteText.GetMessagePersonVideoComplete(), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
		WaitingToBringBackOnButtons = true;
	}

	public bool UpdateMessagePerson(float DeltaTime, Player player)
	{
		bool result = false;
		MainGuy.UpdateCharacter(DeltaTime);
		if (GoldMode)
		{
			UpdateGoldModeMessage(DeltaTime, player);
			return result;
		}
		if (WaitingToBringBackOnButtons)
		{
			if (!MainGuy.personalTextBox.textbox.paragraph.ParagraphIsComplete)
			{
				if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
				{
					MainGuy.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
					player.player.touchinput.MultiTouchTapArray[0].X = -10000000f;
				}
			}
			else
			{
				Timer += DeltaTime;
				if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || Timer > 4f)
				{
					if (AdvertManager.GetAdvertResult() != AdvertResult.CompletedSuccessfully)
					{
						result = true;
					}
					MainGuy.StopTalkingAndCloseTextBox(instantClose: true);
					IsSpeaking = false;
					Timer = 0.3f;
					WaitingToBringBackOnButtons = false;
					player.player.touchinput.MultiTouchTapArray[0].X = -10000000f;
				}
			}
		}
		if (IsSpeaking)
		{
			if (textstate == TextState.Waiting)
			{
				if (AdvertManager.ThereAreVideoAdsToShow() || !AdvertManager.IsCheckingForAvailableAds())
				{
					IsSpeaking = false;
					Timer = 1f;
				}
			}
			else if (textstate == TextState.ReadyToWatch)
			{
				if (!AdvertManager.ThereAreVideoAdsToShow())
				{
					IsSpeaking = false;
					Timer = 1f;
				}
			}
			else if (textstate == TextState.NothingToSee && (AdvertManager.ThereAreVideoAdsToShow() || AdvertManager.IsCheckingForAvailableAds()))
			{
				IsSpeaking = false;
				Timer = 1f;
			}
		}
		if (!IsSpeaking)
		{
			Timer += DeltaTime;
			if (Timer > 0.8f)
			{
				IsSpeaking = true;
				string textToSay = Localization.GetText(1707);
				if (AdvertManager.ThereAreVideoAdsToShow())
				{
					textstate = TextState.ReadyToWatch;
					textToSay = MessagePersonText.GetMessagePersonIntroText();
				}
				else if (AdvertManager.IsCheckingForAvailableAds())
				{
					textstate = TextState.Waiting;
				}
				else
				{
					textstate = TextState.NothingToSee;
					textToSay = MessagePersonText.GetMessagePersonIntroText();
				}
				MainGuy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, textToSay, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
			}
		}
		return result;
	}

	private void UpdateGoldModeMessage(float DeltaTime, Player player)
	{
		if (IsSpeaking)
		{
			return;
		}
		Timer += DeltaTime;
		if (Timer > 0.8f)
		{
			IsSpeaking = true;
			textstate = TextState.None;
			string textToSay = (TunnelOfTimeDesktopRules.IsRecharging(player) ? MessagePersonText.GetGoldModeRechargingText() : MessagePersonText.GetGoldModeIntroText());
			MainGuy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, textToSay, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
		}
	}

	/// <summary>
	/// Called when the Hacksilver bonus closes the cave while the player is still
	/// inside, so the NPC immediately explains why the spin button stopped.
	/// </summary>
	internal void SayCaveIsRecharging()
	{
		MainGuy.StopTalkingAndCloseTextBox();
		IsSpeaking = true;
		Timer = 0f;
		MainGuy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, MessagePersonText.GetGoldModeRechargingText(), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
	}

	public void DrawMessagePerson(SpriteBatch pointspritebatch)
	{
		MainGuy.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
	}
}
