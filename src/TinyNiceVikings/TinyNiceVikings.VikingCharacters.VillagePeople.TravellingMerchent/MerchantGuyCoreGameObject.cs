using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

internal class MerchantGuyCoreGameObject : GameObject
{
	private Rectangle CoreRect;

	private int Frame;

	private int TextCounter;

	private int LocalCampFireFrameCopy;

	private bool Talking;

	public TextBoxWithAnchor textbox;

	private static TapReminder tapreminder;

	private bool ShowingTapper;

	private Vector2 TBoxOffset;

	public MerchantGuyCoreGameObject()
	{
		TBoxOffset = new Vector2(90f, -50f);
		ShowingTapper = false;
		if (tapreminder == null)
		{
			tapreminder = new TapReminder();
		}
		CoreRect = new Rectangle(0, 0, 58, 58);
		DrawRect = CoreRect;
		scale = 3f;
		Frame = 0;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation = new Vector2(-200f, 0f);
		Talking = false;
		if (TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet)
		{
			Game1.timemanager.GetDateTimeNow(out var WasServerTime);
			if (WasServerTime)
			{
				TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet = false;
			}
		}
	}

	public void SayThis(string TextToSay, bool ShorterString = false)
	{
		TextCounter = 0;
		Talking = true;
		string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		if (ShorterString)
		{
			stringLength = "XXXXXXXXXXXXXXXXX";
		}
		textbox = new TextBoxWithAnchor(AssetContainer.RevisedPixelFont, Vector2.Zero, TextToSay, isSpeechBubble: true, stringLength, _AtTop: false, 3f, flashingCursor: false);
		textbox.SetSpeechBubbleDefaultParams(SpeechDirection.RIGHT, isSpeechBubble: true, 4f);
		textbox.UseSpeechAnchorAsVLocation();
	}

	public void StopTalking()
	{
		Talking = false;
	}

	public bool IsTalking()
	{
		return Talking;
	}

	public bool CheckTextBoxForTap(TouchInput touchInput)
	{
		return textbox.CheckTextBoxForTap(touchInput, 60f, 30f, Vector2.Zero, OnlyCheckIfTextBoxComplete: true, UseReleaseTap: true);
	}

	public bool UpdateMerchantGuyCoreGameObject(float DeltaTime, Player player, out bool TouchedTextBox)
	{
		bool flag = false;
		TouchedTextBox = false;
		if (CampFireGlowOnGrass.CampFireFrame != LocalCampFireFrameCopy)
		{
			LocalCampFireFrameCopy = CampFireGlowOnGrass.CampFireFrame;
			Frame++;
			if (Frame > 2)
			{
				Frame = 0;
			}
			DrawRect = CoreRect;
			if (Frame > 0)
			{
				DrawRect.X += (CoreRect.Width + 1) * Frame;
			}
		}
		if (Talking && menuStateManager.menustate == MenuState.CampFire && Sengine.WorldOriginandScale.Y == Sengine.TargetWorldOriginandScale.Y && (!TravellingMerchantRevealManager.IsActive || TravellingMerchantRevealManager.ForceTextUpdate))
		{
			textbox.UpdateTextBoxWithAnchor(DeltaTime);
		}
		if (TownShopFocusManager.ConsumeRequest(TownShopKind.CampFireMerchant))
		{
			flag = true;
		}
		else if (TownShortcut_OverrideManager.ForceOpenNomad)
		{
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			if (vector.X < 1000f && vector.X > 100f && vector.Y < 768f)
			{
				flag = true;
				TownShortcut_OverrideManager.ForceOpenNomad = false;
			}
		}
		else if (player.player.touchinput.ReleaseTapArray[0].X >= 0f)
		{
			Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			location.Y -= (float)DrawRect.Height * scale * 0.5f;
			location.X -= 100f;
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, location, scale, (float)DrawRect.Width * scale, (float)DrawRect.Height * scale + 200f, player.player.touchinput.ReleaseTapArray[0]);
			if (flag)
			{
				player.player.touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			}
			if (flag && flag && !textbox.textbox.paragraph.ParagraphIsComplete)
			{
				flag = false;
				textbox.textbox.AutoCompleteParagraph();
				if (TravellingMerchantRevealManager.CanRevealSomething)
				{
					ShowingTapper = true;
				}
				else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.None)
				{
					TextCounter++;
					if (TextCounter <= 1)
					{
					}
				}
			}
		}
		if (!ShowingTapper && TravellingMerchantRevealManager.CanRevealSomething && !TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet && textbox.textbox.paragraph.ParagraphIsComplete)
		{
			ShowingTapper = true;
		}
		if (ShowingTapper)
		{
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation) + new Vector2(0f, -150f * Sengine.ScreenRatioUpwardsMultiplier.Y));
		}
		if (flag && (!TravellingMerchantRevealManager.CanRevealSomething || TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet))
		{
			bool flag2 = false;
			if (TravellingMerchantRevealManager.CanRevealSomething && TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet)
			{
				Game1.timemanager.GetDateTimeNow(out var WasServerTime);
				if (WasServerTime)
				{
					flag2 = true;
					TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet = false;
				}
			}
			if (!flag2)
			{
				flag = false;
			}
		}
		return flag;
	}

	internal static Rectangle GetFocusScreenRect()
	{
		Vector2 anchor = RenderMath.TranslateWorldSpaceToScreenSpace(new Vector2(-200f, 0f));
		float scale = 3f;
		return new Rectangle((int)(anchor.X - 29f * scale), (int)(anchor.Y - 58f * scale), (int)(58f * scale), (int)(58f * scale));
	}

	public void DrawMerchantGuyCoreGameObject(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
		if (ShowingTapper && !TravellingMerchantRevealManager.IsActive && menuStateManager.menustate == MenuState.CampFire && TravellingMerchantRevealManager.CanRevealSomething && !TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
		if (Talking && TextCounter < 2)
		{
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			textbox.DrawTextBoxWithAnchor(AssetContainer.RevisedPixelFont, AssetContainer.SpriteSheet2, pointspritebatch, vector + new Vector2(90f, -50f));
		}
	}
}
