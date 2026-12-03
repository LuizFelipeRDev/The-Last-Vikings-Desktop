using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class BackGroundForTab
{
	private GenericFrame_Revised frame;

	public BackGroundForTab(HEROTYPE herotype)
	{
		frame = new GenericFrame_Revised(700f, 1000f, new Vector2(512f, 20f), 0f, 0f, MiddleIsBlack: false, SetAlphaToFull: true);
		frame.SetHeading(HeroNames.GetHeroTypeToString(herotype));
	}

	public void UpdateBackGroundForTab()
	{
	}

	public void DrawBackGroundForTab(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		frame.DrawGenericFrame_Revised(pointspritebatch, Offset);
	}
}
