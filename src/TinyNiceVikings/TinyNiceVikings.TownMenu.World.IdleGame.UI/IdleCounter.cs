using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.World.IdleGame.UI;

internal class IdleCounter : GameObject
{
	private string Text;

	private GameObject bucketobj;

	private int Last;

	private float Multiplier;

	public IdleCounter()
	{
		bucketobj = new GameObject();
		bucketobj.SetDrawOriginToCentre();
		bucketobj.DrawRect = new Rectangle(230, 962, 28, 27);
		if (GameFlags.IsCNY || GameFlags.IsEaster || GameFlags.IsCNYTwo)
		{
			bucketobj.DrawRect = new Rectangle(403, 997, 23, 27);
		}
		if (GameFlags.IsValentines)
		{
			bucketobj.DrawRect = new Rectangle(706, 757, 30, 27);
		}
		bucketobj.vLocation = new Vector2(IdleGameUIManager.XPos, 50f);
		bucketobj.scale = 2f;
		bucketobj.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(45f, 0f);
		Last = -1;
		Multiplier = 1f;
	}

	public void UpdateCounter(Player player, float DeltaTime)
	{
		if (Last != player.idlegamestate.CollectedSoFar)
		{
			if (Last != -1)
			{
				Multiplier = 1.5f;
			}
			Last = player.idlegamestate.CollectedSoFar;
		}
		Text = player.idlegamestate.CollectedSoFar + "/" + player.idlegamestate.NextTGT;
		if (Multiplier > 1f)
		{
			Multiplier -= DeltaTime * 2f;
			if (Multiplier < 1f)
			{
				Multiplier = 1f;
			}
		}
	}

	public void DrawIdleCounter(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		bucketobj.scale = 2f * Multiplier;
		bucketobj.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
		TextFunctions.DrawTextWithDropShadow(Text, AssetContainer.TextScaleFour * Multiplier, bucketobj.vLocation + vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, RightJustified: false);
	}
}
