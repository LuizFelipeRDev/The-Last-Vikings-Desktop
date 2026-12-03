using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

namespace TinyNiceVikings.LevelUpView;

internal class LevelUpTextManager
{
	private LerpHandler_Float lerper;

	private string Text;

	private bool Active;

	private GameObject Frame;

	public LevelUpTextManager(Player player)
	{
		Text = HeroNames.GetHeroTypeToString((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp) + " HAS ASCENDED";
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -700f, 0f, 3f);
		Active = false;
		Frame = new GameObject();
		Frame.DrawRect = new Rectangle(292, 24, 1, 18);
		Frame.SetDrawOriginToCentre();
		Frame.DrawOrigin.X = 0f;
	}

	public void UpdateLevelUpTextManager(float DeltaTime, bool LightiningIsComplete)
	{
		if (LightiningIsComplete)
		{
			Active = true;
			lerper.UpdateLerpHandler(DeltaTime);
		}
	}

	public void DrawLevelUpTextManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			Frame.Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(0f, 200f + lerper.Value - 5f), new Vector2(1024f, 4f));
			TextFunctions.DrawJustifiedText(Text, 6f, new Vector2(512f, 200f + lerper.Value), new Color(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z), 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		}
	}
}
