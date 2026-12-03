using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Lerp;
using SEngine.Localization;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets;

internal class PhoenixForIntro : AnimatedGameObject
{
	private TextBoxWithAnchor personalTextBox;

	private int StringCount;

	private PopLerper poplerper;

	private LerpHandler_Float lerper;

	private LerpHandler_Float LeftLerper;

	public bool IsExiting;

	private bool IsDone;

	public PhoenixForIntro()
	{
		int Farmes = 0;
		float FrameRate = 0f;
		Texture2D texture = AssetContainer.UISheet;
		Weapon weapon = Weapon.None;
		DrawRect = PetData.GetPetAnimation(PETTYPE.Saviour, ref Farmes, ref FrameRate, ref texture, ref weapon);
		scale = 6f;
		SetDrawOriginToCentre();
		SetUpAnimation(DrawRect, Farmes, StartOnRandomFrame: true, FrameRate, FrameRate, Game1.Rnd);
		vLocation = new Vector2(300f, 450f);
	}

	public void Reset()
	{
		IsDone = false;
		IsExiting = false;
		poplerper = new PopLerper();
		StringCount = 0;
		string text = Localization.GetText(1287);
		personalTextBox = new TextBoxWithAnchor(AssetContainer.RevisedPixelFont, Vector2.Zero, text, isSpeechBubble: true, "XXXXXXXXXXXXXXXXXXXX", _AtTop: false, AssetContainer.TextBoxTextSize, flashingCursor: false);
		personalTextBox.SetSpeechBubbleDefaultParams(SpeechDirection.RIGHT, isSpeechBubble: true, 4f);
		lerper = new LerpHandler_Float();
		LeftLerper = new LerpHandler_Float();
		LeftLerper.SetLerp(SetStartingSize: true, -600f, 0f, 3f);
	}

	public bool UpdatePhoenixForIntro(float DeltaTime, Player player)
	{
		bool result = false;
		poplerper.OnUpdate(DeltaTime);
		scale = 6f;
		LeftLerper.UpdateLerpHandler(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		if (LeftLerper.Value > -1f)
		{
			personalTextBox.UpdateTextBoxWithAnchor(DeltaTime);
			if (!IsExiting && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				if (personalTextBox.textbox.paragraph.ParagraphIsComplete)
				{
					lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
					IsExiting = true;
				}
				else
				{
					personalTextBox.textbox.paragraph.AutoCompleteParagraph();
				}
			}
		}
		UpdateAnimation(DeltaTime);
		if (IsExiting && lerper.Value > 800f && !IsDone)
		{
			result = true;
			IsDone = true;
		}
		return result;
	}

	public void DrawPhoenixForIntro(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.PeopleSheet, new Vector2(LeftLerper.Value + lerper.Value, 0f));
		personalTextBox.DrawTextBoxWithAnchor(AssetContainer.RevisedPixelFont, AssetContainer.SpriteSheet2, pointspritebatch, vLocation + new Vector2(180f + LeftLerper.Value + lerper.Value, -240f));
	}
}
