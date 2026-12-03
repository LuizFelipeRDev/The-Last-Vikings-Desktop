using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackFullscreenBlackOut;

internal class SuperScrollerPiece : GameObject
{
	private GameObject InfrontPiece;

	private Vector2 vScale;

	private Vector2 Direction;

	private float Speed;

	public SuperScrollerPiece(float Scale)
	{
		scale = Scale;
		InfrontPiece = new GameObject();
		InfrontPiece.DrawRect = new Rectangle(250, 421, 6, 163);
		DrawRect = new Rectangle(250, 421, 6, 163);
		vScale = new Vector2(scale * 0.5f + 8f * MathStuff.getRandomFloat(20f, 30f, Game1.Rnd), Scale * 2f);
		Direction = new Vector2(-1f, 0f);
		Speed = Scale * 300f;
		vLocation = new Vector2(MathStuff.getRandomFloat(0f, 1024f, Game1.Rnd), MathStuff.getRandomFloat(-(DrawRect.Height / 2 * (int)Scale * 2), 768f, Game1.Rnd));
	}

	public void Activate(bool InstantClr, Vector3 Clr, Vector3 FrontLineColour)
	{
		float num = 0.2f + scale * 0.2f;
		float num2 = 0.4f;
		float num3 = 0.3f;
		if (InstantClr)
		{
			SetAllColours(Clr);
			SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, num * num3);
			InfrontPiece.SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, num * num2);
			InfrontPiece.SetColours(TargetColoursOnly: true, 0.3f, 0f, 0f, 0f, FrontLineColour.X, FrontLineColour.Y, FrontLineColour.Z);
		}
		else
		{
			SetColours(TargetColoursOnly: true, 0.3f, 0f, 0f, 0f, Clr.X, Clr.Y, Clr.Z);
			SetAlpha(num * num3);
			InfrontPiece.SetColours(TargetColoursOnly: true, 0.3f, 0f, 0f, 0f, FrontLineColour.X, FrontLineColour.Y, FrontLineColour.Z);
			InfrontPiece.SetAlpha(num * num2);
		}
	}

	public void Deacivate()
	{
		SetAlpha(AlphaTargetOnly: true, 0.2f, fAlpha, 0f);
		InfrontPiece.SetAlpha(AlphaTargetOnly: true, 0.2f, fAlpha, 0f);
	}

	public void UpdateSuperScrollerPiece(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		InfrontPiece.UpdateColours(DeltaTime);
		vLocation += Direction * Speed * DeltaTime;
		if (Direction.X < 0f)
		{
			if (vLocation.X + vScale.X * (float)DrawRect.Width < 0f)
			{
				vLocation.X += vScale.X * (float)DrawRect.Width + 1024f;
			}
		}
		else if (Direction.X > 0f && vLocation.X > 0f)
		{
			vLocation.X -= vScale.X * (float)DrawRect.Width + 1024f;
		}
	}

	public void DrawvSuperScrollerPiece(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Vector2.Zero, vScale);
		InfrontPiece.Draw(pointspritebatch, AssetContainer.UISheetThree, vLocation, vScale);
	}
}
