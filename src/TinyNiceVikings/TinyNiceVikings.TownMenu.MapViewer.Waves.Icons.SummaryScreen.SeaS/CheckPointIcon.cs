using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.SeaS;

internal class CheckPointIcon : GameObject
{
	public ParagraphTeletext paragraph;

	private GameObject whiteboxframe;

	private Vector2 WhiteBoxvScale;

	private Vector2 TextOffset;

	private bool IsCheckPoint;

	private static GameObject[] corners;

	private float AnimTimer;

	private float FrameTimer;

	private int ExpansionFrame;

	public CheckPointIcon(bool ChainIsBroken, bool _IsCheckPoint)
	{
		bool flag = true;
		IsCheckPoint = _IsCheckPoint;
		if (corners == null)
		{
			corners = new GameObject[4];
			for (int i = 0; i < corners.Length; i++)
			{
				corners[i] = new GameObject();
				corners[i].scale = 3f;
				corners[i].DrawRect = new Rectangle(563 + i * 7, 134, 6, 6);
				corners[i].SetDrawOriginToCentre();
				corners[i].vLocation = new Vector2(-155f, 600f);
			}
		}
		SetOriginForCorners(0);
		if (IsCheckPoint)
		{
			for (int j = 0; j < corners.Length; j++)
			{
				corners[j].DrawRect.Y = 141;
			}
			whiteboxframe = new GameObject();
			whiteboxframe.DrawRect = Game1.WHitePixelRect;
			whiteboxframe.SetDrawOriginToCentre();
			whiteboxframe.SetAllColours(ColourData.StandardDarkBGCenter);
			WhiteBoxvScale = new Vector2(140f, 70f);
			whiteboxframe.vLocation = new Vector2(20f, 0f);
			paragraph = new ParagraphTeletext(DrawWithaFrame: false);
			float textscale = AssetContainer.TextBoxTextSize;
			if (flag)
			{
				textscale = AssetContainer.TextScaleTwo;
				WhiteBoxvScale = new Vector2(110f, 70f);
				whiteboxframe.vLocation.X = 13f;
			}
			paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, textscale, Localization.GetText(2076), "XXXXXXXXX", drawWithFrame: false);
			if (ChainIsBroken)
			{
				paragraph.linemaker.SetAllColours(ColourData.GreyTextColour);
			}
			else
			{
				paragraph.linemaker.SetAllColours(ColourData.MainGreen);
			}
			paragraph.AutoCompleteParagraph();
			paragraph.linemaker.vLocation = new Vector2(50f, -50f);
			if (flag)
			{
				paragraph.linemaker.vLocation.Y = 50f;
			}
		}
		DrawRect = new Rectangle(599, 125, 16, 16);
		scale = 3f;
		SetDrawOriginToCentre();
		vLocation = new Vector2(-140f, 170f);
		TextOffset = new Vector2(30f, -25f);
		if (flag)
		{
			vLocation = new Vector2(-155f, 600f);
			TextOffset = new Vector2(30f, -20f);
		}
		if (ChainIsBroken)
		{
			SetAllColours(0.5f, 0.5f, 0.5f);
			SetAlpha(0.7f);
			for (int k = 0; k < corners.Length; k++)
			{
				corners[k].SetAllColours(0.5f, 0.5f, 0.5f);
				corners[k].SetAlpha(0.7f);
			}
		}
		else
		{
			for (int l = 0; l < corners.Length; l++)
			{
				corners[l].SetAllColours(1f, 1f, 1f);
				corners[l].SetAlpha(1f);
			}
		}
		if (!IsCheckPoint)
		{
			for (int m = 0; m < corners.Length; m++)
			{
				corners[m].DrawRect.Y = 134;
			}
		}
	}

	private void SetOriginForCorners(int _Exoansion)
	{
		int num = 0;
		if (IsCheckPoint)
		{
			num = 3;
		}
		corners[0].DrawOrigin = new Vector2(6 - num + _Exoansion, 6 - num + _Exoansion);
		corners[1].DrawOrigin = new Vector2(num - _Exoansion, 6 - num + _Exoansion);
		corners[2].DrawOrigin = new Vector2(6 - num + _Exoansion, num - _Exoansion);
		corners[3].DrawOrigin = new Vector2(num - _Exoansion, num - _Exoansion);
	}

	public void UpdateCheckPointIcon(float DeltaTime)
	{
		if (!IsCheckPoint)
		{
			return;
		}
		if (AnimTimer < 0.1f)
		{
			AnimTimer += DeltaTime;
		}
		else
		{
			if (ExpansionFrame >= 8)
			{
				return;
			}
			UpdateColours(DeltaTime);
			FrameTimer += DeltaTime;
			if (FrameTimer > 0.04f)
			{
				ExpansionFrame++;
				if (ExpansionFrame > 3)
				{
					SetOriginForCorners(ExpansionFrame - 3);
				}
				FrameTimer = 0f;
				DrawRect = new Rectangle(599 + (8 - ExpansionFrame), 125 + (8 - ExpansionFrame), ExpansionFrame * 2, ExpansionFrame * 2);
				SetDrawOriginToCentre();
			}
		}
	}

	public void DrawCheckPointIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (IsCheckPoint)
		{
			whiteboxframe.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation + whiteboxframe.vLocation, WhiteBoxvScale);
			paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + vLocation + TextOffset);
			if (ExpansionFrame > 0)
			{
				Draw(pointspritebatch, AssetContainer.UISheet, Offset);
			}
			if (ExpansionFrame < 16)
			{
				for (int i = 0; i < corners.Length; i++)
				{
					corners[i].Draw(pointspritebatch, AssetContainer.UISheet, Offset);
				}
			}
		}
		else
		{
			for (int j = 0; j < corners.Length; j++)
			{
				corners[j].Draw(pointspritebatch, AssetContainer.UISheet, Offset);
			}
		}
	}
}
