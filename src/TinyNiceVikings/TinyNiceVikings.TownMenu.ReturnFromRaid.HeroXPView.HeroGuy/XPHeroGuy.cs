using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

internal class XPHeroGuy : AnimatedGameObject
{
	private Texture2D texturetodrawherowith;

	public XPHeroGuy(Player player)
	{
		scale = 6f;
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
		vLocation.Y = Sengine.ReferenceScreenRes.Y * 0.7f;
		SetUpAnimation(HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref texturetodrawherowith, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() == 1), 5, StartOnRandomFrame: true, 0.04f, 0.04f, Game1.Rnd);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
	}

	public void UpdateXPHeroGuy(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
		AnimationFrameRate = 0.06f;
	}

	public void DrawXPHeroGuy(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, texturetodrawherowith, Offset);
	}
}
