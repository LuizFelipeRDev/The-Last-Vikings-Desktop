using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.HintText;

internal class SocialHintTextManager
{
	private ScreenFade screenfade;

	public bool IsActive;

	private bool Exiting;

	private int Index;

	private bool IsFinalEntry;

	private ValkyrieWithTextBox valkyriewithtextbox;

	private bool ValyrieIsOffScreen;

	public void Activate(FRIENDSLISTVIEWERTYPE thisviewtype)
	{
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		screenfade.BeginCustomFade(FadeToBlack: true, 0.8f);
		IsActive = true;
		IsFinalEntry = false;
		Index = 0;
		ValyrieIsOffScreen = false;
		Exiting = false;
		valkyriewithtextbox = new ValkyrieWithTextBox(TextForSocialHint.GetText(thisviewtype, ref Index, ref IsFinalEntry), new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
	}

	public void UpdateSocialHintTextManager(float DeltaTime, Player player, FRIENDSLISTVIEWERTYPE thisviewtype)
	{
		if (!IsActive)
		{
			return;
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			bool flag = valkyriewithtextbox.AutoCompletText();
			if (flag && !IsFinalEntry)
			{
				valkyriewithtextbox.SetNewText(TextForSocialHint.GetText(thisviewtype, ref Index, ref IsFinalEntry), SpeechDirection.RIGHT);
			}
			else if (flag && !Exiting)
			{
				Exiting = true;
				valkyriewithtextbox.FlyOff();
				screenfade.BeginCustomFade(FadeToBlack: false, 0f);
			}
		}
		if (valkyriewithtextbox.UpdateValkyrieWithTextBox(DeltaTime))
		{
			ValyrieIsOffScreen = true;
		}
		screenfade.UpdateScreenFade(DeltaTime);
		if (Exiting && ValyrieIsOffScreen && screenfade.fAlpha < 0.001f)
		{
			IsActive = false;
		}
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
	}

	public void DrawSocialHintTextManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
			valkyriewithtextbox.DrawValkyrieWithTextBox(pointspritebatch);
		}
	}
}
