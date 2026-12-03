using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay.Status;

internal class StatusEntryBar : GameObject
{
	private Vector2 vScale;

	public string Text;

	private GameObject TextObject;

	private int ListIndex;

	private bool IsFadingIn;

	private float DelayTime;

	public float TextAlphaMod;

	public bool Selected;

	public StatusEntryBar(int Index, string TextToWrite, bool Heading = false, float StartLocation = 250f, float OverrideMiddle = -1f, float VerticalGap = 80f)
	{
		if (string.IsNullOrEmpty(TextToWrite))
		{
			TextToWrite = " ";
		}
		ListIndex = Index;
		DelayTime = (float)ListIndex * 0.2f;
		vScale = new Vector2(500f, 50f);
		SetAllColours(0f, 0f, 0f);
		SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 0.4f);
		if (OverrideMiddle == -1f)
		{
			vLocation.X = vScale.X * 0.5f + 50f;
		}
		else
		{
			vLocation.X = OverrideMiddle;
		}
		vLocation.Y = StartLocation + (float)Index * VerticalGap;
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		TextObject = new GameObject();
		TextObject.SetAllColours(1f, 1f, 1f);
		TextObject.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
		TextObject.scale = AssetContainer.TextScaleFour;
		TextObject.vLocation = new Vector2(vScale.X * -0.5f + 10f, -13f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Text = TextToWrite.ToUpper();
		if (Heading)
		{
			TextObject.SetAllColours(ColourData.GoldTextColour);
		}
		TextAlphaMod = 1f;
	}

	public void UpdateStatusEntryBar(float DeltaTime)
	{
		if (DelayTime > 0f)
		{
			DelayTime -= DeltaTime;
			return;
		}
		UpdateColours(DeltaTime);
		TextObject.UpdateColours(DeltaTime);
	}

	public bool CheckCollisionOnThisBar(Player player)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, 1f, vScale.X, vScale.Y, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void Select(bool Select = true)
	{
		if (Select)
		{
			Selected = true;
			SetAllColours(ColourData.BrightGoldTextColour);
		}
		else
		{
			Selected = false;
			SetAllColours(0f, 0f, 0f);
		}
	}

	public void Exit()
	{
		TextObject.SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
		SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
	}

	public void DrawStatusEntryBar(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		float num = 1f;
		if (Selected)
		{
			num = 0.5f + FlashingAlpha.Slow.fAlpha * 0.5f;
		}
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation, vScale, 0f, DrawInToRectangle: true, DrawRect, fAlpha * num, GetColour(), DrawOrigin);
		TextFunctions.DrawTextWithDropShadow(Text, TextObject.scale, vLocation + Offset + TextObject.vLocation, TextObject.GetColour(), TextObject.fAlpha * TextAlphaMod, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
