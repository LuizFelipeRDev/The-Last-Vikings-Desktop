using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal class BoldHold_Message : GameObject
{
	private float MessageTimer;

	private static ParagraphTeletext paragraph;

	public BoldHold_Message()
	{
		if (paragraph == null)
		{
			paragraph = new ParagraphTeletext(DrawWithaFrame: false);
			paragraph.SetUpParagraph(new Vector2(0f, 0f), 0f, AssetContainer.PixelFont, 4f, "HOLD THE RIGHT OF THE THE SCREEN TO ROW", "XXXXXXXXXXXXXXXXX", drawWithFrame: false);
			paragraph.AutoCompleteParagraph();
			paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
		}
		vLocation = new Vector2(850f, 350f);
		SetAlpha(0f);
	}

	public void ActiavteBoldHold()
	{
		bActive = true;
		MessageTimer = 0f;
		SetAlpha(AlphaTargetOnly: true, 0.1f, 0f, 1f);
	}

	public void UpdateBoldHold_Message(float DeltaTime, float OffsetY)
	{
		GenericUpdate(DeltaTime);
		if (bActive)
		{
			if (OffsetY != 0f)
			{
				MessageTimer = 1f;
				SetAlpha(AlphaTargetOnly: false, 0.2f, 1f, 0f);
			}
			UpdateColours(DeltaTime);
			if (MessageTimer > 1.2f && fTargetAlpha != 0f)
			{
				SetAlpha(AlphaTargetOnly: false, 0.6f, 1f, 0f);
			}
			if (fAlpha == 0f && MessageTimer > 1f)
			{
				bActive = false;
			}
			MessageTimer += DeltaTime;
		}
	}

	private void GenericUpdate(float DeltaTime)
	{
		paragraph.linemaker.ColourCycle(0.8f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z, 1f, 1f, 1f);
		paragraph.linemaker.UpdateColours(DeltaTime);
	}

	public void DrawBoldHold_Message(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			paragraph.linemaker.fAlpha = fAlpha;
			paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, vLocation, CenterJustify: true);
		}
	}
}
