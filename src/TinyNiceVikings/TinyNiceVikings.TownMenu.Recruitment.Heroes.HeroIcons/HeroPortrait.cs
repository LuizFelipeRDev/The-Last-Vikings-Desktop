using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroPortrait : GameObject
{
	private bool IsGhost;

	private EVOLUTIONTYPE evotype;

	private HEROTYPE herotype;

	private Texture2D texturetodrawherowith;

	public HeroPortrait(HEROTYPE _herotype, EVOLUTIONTYPE _evotype = EVOLUTIONTYPE.None)
	{
		evotype = _evotype;
		herotype = _herotype;
		DrawRect = HeroData.GetHeroPortraitRectangle(herotype, ref texturetodrawherowith, evotype == EVOLUTIONTYPE.IsLevelOne);
		scale = 2f;
		SetDrawOriginToCentre();
		IsGhost = false;
	}

	public void CheckEvolutionStatusOfResetIcons(EVOLUTIONTYPE evoutiontype)
	{
		if (evotype != evoutiontype)
		{
			evotype = evoutiontype;
			DrawRect = HeroData.GetHeroPortraitRectangle(herotype, ref texturetodrawherowith, evotype == EVOLUTIONTYPE.IsLevelOne);
		}
	}

	public void SetLocked()
	{
		SetAllColours(0f, 0f, 0f);
	}

	public void SetToGhost()
	{
		IsGhost = true;
		SetAllColours(0f, 1f, 0f);
	}

	public void UpdateHeroPortrait(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawHeroPortrait(SpriteBatch pointspritebacth, Vector2 Offset)
	{
		Draw(pointspritebacth, texturetodrawherowith, Offset);
	}
}
