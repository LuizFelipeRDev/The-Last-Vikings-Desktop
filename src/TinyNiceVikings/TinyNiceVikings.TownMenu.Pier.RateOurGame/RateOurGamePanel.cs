using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Pier.RateOurGame;

internal class RateOurGamePanel
{
	private GenericFrame_Revised genericframe;

	private ParagraphTeletext paragraph;

	private Vector2 Offset;

	private LerpHandler_Float lerper;

	private float XPos;

	private UITextButton OKbtn;

	private UITextButton Backbtn;

	private UITextButton Nobtn;

	private bool Exiting;

	public RateOurGamePanel()
	{
		Exiting = false;
		XPos = 750f;
		float num = 100f;
		genericframe = new GenericFrame_Revised(500f, 450f, new Vector2(XPos, num), 0f, 0f);
		genericframe.SetHeading(Localization.GetText(1611));
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(new Vector2(0f, num + 140f * Sengine.ScreenRatioUpwardsMultiplier.Y), 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextScaleFour, "MIGHTY WARRIOR OF THE VIKING REALM, WOULD YOU LIKE TO RATE THE LAST VIKINGS?", "XXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		OKbtn = new UITextButton(Localization.GetText(1612), 0.6666f);
		Nobtn = new UITextButton(Localization.GetText(1613), 0.6666f);
		float num2 = 440f;
		Nobtn.vLocation = new Vector2(XPos - 100f, num + num2);
		OKbtn.vLocation = new Vector2(XPos + 100f, num + num2);
	}

	public bool UpdateRateOurGamePanel(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		genericframe.UpdateGenericFrame_Revised(DeltaTime);
		if (Offset.X == 0f)
		{
			bool flag = Nobtn.IsClicked(player.player.touchinput, Offset, 10f, 20f);
			bool flag2 = OKbtn.IsClicked(player.player.touchinput, Offset, 10f, 20f);
			if (player.inputmap.BackTapped)
			{
				flag = true;
				player.inputmap.ConsumBackButton();
			}
			if (flag || flag2)
			{
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
				if (flag2)
				{
					AppStoreLinker.OpenAppStore(ExternalLinks.TheLastVikings);
				}
			}
		}
		if (Exiting && lerper.Value > 900f)
		{
			result = true;
		}
		return result;
	}

	public void DrawRateOurGamePanel(SpriteBatch pointspritebatch)
	{
		genericframe.DrawGenericFrame_Revised(pointspritebatch, Offset);
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + new Vector2(XPos, -20f * Sengine.UltraWideSreenUpwardsMultiplier), CenterJustify: true);
		Nobtn.DrawButton(pointspritebatch, Offset);
		OKbtn.DrawButton(pointspritebatch, Offset);
	}
}
