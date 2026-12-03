using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackStats;

internal class AttackStatEntry : GameObject
{
	private LerpHandler_Float ExitLerper;

	private Vector2 VerticalLocation;

	private int CurrentListIndex;

	private float HeightPosition;

	private string ThisText;

	private GameObject Block;

	private Vector2 BlockScale;

	private LerpHandler_Float VerticalLerper;

	private float Timer;

	private GameObject Icon;

	public AttackStatEntry(HEROSKILL skilltoattackwith, int HeroLevel, int HeightIndex)
	{
		ExitLerper = new LerpHandler_Float();
		CurrentListIndex = HeightIndex;
		Vector3 Clr = Vector3.Zero;
		Icon = new GameObject();
		ThisText = landBattlePowerUpData.GetDescriptorForThisPowerUp(skilltoattackwith, HeroLevel, ref Clr, ref Icon.DrawRect);
		scale = AssetContainer.TextScaleFour;
		VerticalLerper = new LerpHandler_Float();
		VerticalLerper.SetLerp(SetStartingSize: true, GetVerticalHeight(HeightIndex), GetVerticalHeight(HeightIndex), 3f);
		vLocation.X = 980f;
		vLocation.X -= SpringFontUtil.MeasureString(ThisText, AssetContainer.RevisedPixelFont).X * scale;
		vLocation.Y = 200f;
		Timer = 2f;
		SetAllColours(Clr);
		Icon.scale = 2f;
		Icon.vLocation.X = (float)(-Icon.DrawRect.Width) * Icon.scale;
		Icon.vLocation.X -= 5f;
		Icon.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
		Block = new GameObject();
		Block.SetAllColours(0f, 0f, 0f);
		Block.DrawRect = Game1.WHitePixelRect;
		BlockScale = SpringFontUtil.MeasureString(ThisText, AssetContainer.RevisedPixelFont) * scale;
		Icon.vLocation.Y += BlockScale.Y * 0.5f;
		BlockScale += new Vector2(6f, 6f);
		BlockScale.X -= Icon.vLocation.X;
		BlockScale.X += 5f;
		Block.vLocation = new Vector2(-3f, -3f);
		Block.vLocation.X += Icon.vLocation.X;
		Block.vLocation.X -= 5f;
		Block.SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 0.2f);
		SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 1f);
		bActive = true;
	}

	public void SetUpNewEntry()
	{
		ExitLerper.TargetValue = 0f;
		ExitLerper.Value = 0f;
	}

	public void UpdateAttackStatEntry(float DeltaTime, int Index)
	{
		if (!bActive)
		{
			return;
		}
		UpdateColours(DeltaTime);
		Block.UpdateColours(DeltaTime);
		if (CurrentListIndex != Index)
		{
			CurrentListIndex = Index;
			VerticalLerper.SetLerp(SetStartingSize: false, VerticalLerper.TargetValue, GetVerticalHeight(CurrentListIndex), 3f);
		}
		if (Timer > 0f)
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				ExitLerper.SetLerp(SetStartingSize: false, 0f, 500f, 3f);
			}
		}
		VerticalLerper.UpdateLerpHandler(DeltaTime);
		ExitLerper.UpdateLerpHandler(DeltaTime);
		if (ExitLerper.Value > 450f)
		{
			bActive = false;
		}
	}

	private float GetVerticalHeight(int Index)
	{
		return Index * 50;
	}

	public void DrawAttackStatEntry(SpriteBatch pointspritebatch)
	{
		Block.Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + new Vector2(ExitLerper.Value, VerticalLerper.Value), BlockScale);
		Icon.Draw(pointspritebatch, AssetContainer.UISheetThree, vLocation + new Vector2(ExitLerper.Value, VerticalLerper.Value));
		TextFunctions.DrawTextWithDropShadow(ThisText, scale, vLocation + new Vector2(ExitLerper.Value, VerticalLerper.Value), GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
