using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.Colossus;

internal class ColosusMonster : AnimatedGameObject
{
	private Vector2 vScale;

	private static float StoppingPos = 850f;

	private TextBoxWithAnchor personalTextBox;

	private bool ShowTextNow;

	private Vector2 TextBoxLocation;

	private bool IsDefeatedMonster;

	private float CSTimer;

	private SinkingController singkingcontroller;

	private bool IsSinking;

	private Vector2 ShakerOffset;

	private bool AccelerationActive = false;

	internal static Rectangle GuardianRect = new Rectangle(308, 643, 136, 172);

	private TownName Townname;

	private int Wave;

	private bool ShowingTapHint;

	public ColosusMonster(TownName _townname, int _Wave, int RewardIndex, bool ISForColosusDefeeat = false)
	{
		bActive = true;
		Wave = _Wave;
		Townname = _townname;
		IsSinking = false;
		IsDefeatedMonster = ISForColosusDefeeat;
		SetDrawOriginToCentre();
		vScale = new Vector2(400f, 600f);
		vLocation = new Vector2(0f, inGameBoatPositionController.boatY + 80f);
		vLocation.X = WorldLayoutData.GetTownLocation((int)_townname);
		vLocation.X += 650f;
		string colosusText = ColosusText.GetColosusText(RewardIndex, ISForColosusDefeeat);
		ShowingTapHint = false;
		personalTextBox = new TextBoxWithAnchor(AssetContainer.RevisedPixelFont, Vector2.Zero, colosusText, isSpeechBubble: true, "XXXXXXXXXXXXXXXXX", _AtTop: false, AssetContainer.TextBoxTextSize, flashingCursor: false);
		personalTextBox.SetSpeechBubbleDefaultParams(SpeechDirection.LEFT, isSpeechBubble: true, 4f);
		ShowTextNow = false;
		scale = 3f;
		SetUpAnimation(GuardianRect, 4, StartOnRandomFrame: false, 0.2f, 0.2f, Game1.Rnd);
		DrawOrigin.Y = DrawRect.Height;
	}

	public void StopTalking()
	{
		if (personalTextBox != null)
		{
			personalTextBox.textbox.DeactivateBox();
		}
	}

	public bool UpdateColosusMonster(float DeltaTime, Player player)
	{
		bool flag = false;
		if (bActive)
		{
			UpdateAnimation(DeltaTime);
			float x = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation).X;
			if (x < 1024f)
			{
				float num = 755f;
				if (!AccelerationActive)
				{
					if (x < num + 50f)
					{
						ColosusManager.ColosusHidingUI = true;
						ShowTextNow = true;
					}
					if (x > num)
					{
						ColosusManager.ColosusBlockingMovementMultiplierier = 1f - (1024f - x) / (1024f - num);
					}
					else
					{
						ColosusManager.ColosusBlockingMovementMultiplierier = 0f;
					}
				}
				else
				{
					if (ColosusManager.ColosusBlockingMovementMultiplierier < 1f)
					{
						ColosusManager.ColosusBlockingMovementMultiplierier += DeltaTime;
					}
					if (ColosusManager.ColosusBlockingMovementMultiplierier >= 1f)
					{
						ColosusManager.ColosusBlockingMovementMultiplierier = 1f;
						flag = true;
					}
				}
			}
			if (ShowTextNow)
			{
				personalTextBox.UpdateTextBoxWithAnchor(DeltaTime);
				TextBoxLocation = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
				TextBoxLocation.X -= personalTextBox.GetTopRightLocationOfSpeechBubble().X;
				TextBoxLocation.Y -= 500f;
			}
			if (!IsDefeatedMonster && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				if (personalTextBox.textbox.paragraph.ParagraphIsComplete)
				{
					if (!ShowingTapHint)
					{
						TownAttackIcon_O.ForceShowTapDueToCollosus = true;
						ShowingTapHint = true;
						personalTextBox = new TextBoxWithAnchor(AssetContainer.RevisedPixelFont, Vector2.Zero, "SELECT THE TOWN AND ATTACK IT! IT IS YOUR ONLY OPTION FOR NOW!!", isSpeechBubble: true, "XXXXXXXXXXXXXXXXX", _AtTop: false, AssetContainer.TextBoxTextSize, flashingCursor: false);
						personalTextBox.SetSpeechBubbleDefaultParams(SpeechDirection.LEFT, isSpeechBubble: true, 4f);
					}
				}
				else
				{
					personalTextBox.textbox.AutoCompleteParagraph();
				}
			}
			if (IsDefeatedMonster && ShowTextNow)
			{
				CSTimer += DeltaTime;
				if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && DrawRect.Height != 0 && !IsSinking)
				{
					if (!personalTextBox.textbox.paragraph.ParagraphIsComplete)
					{
						personalTextBox.textbox.paragraph.AutoCompleteParagraph();
					}
					else
					{
						IsSinking = true;
						SoundEffectsManager.PlaySpecificSound(SoundEffectType.FirreForForge);
						singkingcontroller = new SinkingController(this);
					}
				}
				if (IsSinking)
				{
					singkingcontroller.UpdateSinkingController(DeltaTime, ref ShakerOffset);
					DrawRect.Height = (int)singkingcontroller.SinkHeight;
					DrawOrigin.Y = DrawRect.Height;
					if (DrawRect.Height == 0)
					{
						AccelerationActive = true;
					}
				}
			}
			if (flag && IsSinking)
			{
				player.trophy_andworldprogress.SetGuardianCompleteAfterCutSCene(Townname, Wave, player.stats);
			}
		}
		return flag;
	}

	public void DrawColosusMonster(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.CreepSheet, vLocation + ShakerOffset, scale, 0f);
			if (!IsSinking && ShowTextNow)
			{
				personalTextBox.DrawTextBoxWithAnchor(AssetContainer.RevisedPixelFont, AssetContainer.SpriteSheet2, pointspritebatch, TextBoxLocation);
			}
			else if (singkingcontroller != null)
			{
				singkingcontroller.DrawSinkingController(pointspritebatch, vLocation);
			}
		}
	}
}
