using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.LB_PowerUnlocked;

internal class LandBattleIcon : GameObject
{
	private ParagraphForNewSkill heroskilltext;

	public LandBattleIcon(HeroSkillPrimaryType skill)
	{
		HeroSpecialsLandBattle.GetHeroSkillPrimaryTypeToString(skill, ref DrawRect);
		SetDrawOriginToCentre();
		vLocation = new Vector2(512f, 150f * Sengine.UltraWideSreenUpwardsMultiplier);
		heroskilltext = new ParagraphForNewSkill(skill);
		scale = 7f;
	}

	public void DrawLandBattleIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X = 0f;
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset, scale * Sengine.ScreenRationReductionMultiplier.Y, fAlpha);
		heroskilltext.DrawParagraphForNewSkill(pointspritebatch, Offset);
	}
}
