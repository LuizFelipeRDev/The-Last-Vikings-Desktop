using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Text;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.Adverts_Custom;

internal class InformationOverlay
{
	private ScreenFade screenfade;

	public bool Active;

	private QuestionMarkButton questionmarkbutton;

	private LerpHandler_Float lerper;

	private ParagraphTeletext paragraph;

	private LerpHandler_Float Exitlerper;

	private bool Exiting;

	public InformationOverlay()
	{
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		questionmarkbutton = new QuestionMarkButton();
		questionmarkbutton.vLocation = new Vector2(950f, 80f);
		questionmarkbutton.scale = 3f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 300f, 0f, 2f);
		Exitlerper = new LerpHandler_Float();
	}

	public void UpdateInformationOverlay(bool _Exiting, Player player, float DeltaTime)
	{
		Exitlerper.UpdateLerpHandler(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		if (!Active && lerper.Value == 0f && questionmarkbutton.UpdateQuestionMarkButton(player, Vector2.Zero) && !_Exiting)
		{
			player.player.touchinput.EmptyTouchInput();
			Active = true;
			screenfade.BeginCustomFade(FadeToBlack: true, 0.8f);
			paragraph = new ParagraphTeletext(DrawWithaFrame: false);
			paragraph.SetUpParagraph(new Vector2(512f, 150f), 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextScaleFour, "ABOUT THIS SCREEN:~~WHEN THERE ARE NO ADVERTS AVIALABLE FROM OUR PARTNERS, WE SHOW OUR OWN.~~THESE ADVERTS ARE EITHER For THINGS RELATING TO SPRINGLOADED AND OUR GAMES, THINGS WE LOVE, OR CAUSES WE THINK ARE WORTHWHILE.~~SPRINGLOADED ARE NOT AFFILIATED WITH ANY OF THE CHARITIES WE LINK TO, AND DO NOT BENEFIT FROM DOING THIS".ToUpper(), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
			paragraph.linemaker.SetAllColours(1f, 1f, 1f);
			paragraph.linemaker.SetAlpha(0.7f);
			Exitlerper = new LerpHandler_Float();
			Exitlerper.SetLerp(SetStartingSize: true, 0f, 0f, 3f);
			Exiting = false;
		}
		if (!Active)
		{
			return;
		}
		screenfade.UpdateScreenFade(DeltaTime);
		Exitlerper.UpdateLerpHandler(DeltaTime);
		paragraph.UpdateParagraphTeleText(DeltaTime);
		if (!Exiting)
		{
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped)
			{
				if (!paragraph.ParagraphIsComplete)
				{
					paragraph.AutoCompleteParagraph();
					return;
				}
				Exiting = true;
				Exitlerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
				screenfade.BeginCustomFade(FadeToBlack: false, 0f);
			}
		}
		else if (screenfade.fAlpha == 0f)
		{
			Active = false;
		}
	}

	public void DrawInformationOverlay(SpriteBatch pointspritebatch)
	{
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, new Vector2(lerper.Value, 0f));
		if (Active)
		{
			screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
			paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, new Vector2(0f, Exitlerper.Value), CenterJustify: true);
		}
	}
}
