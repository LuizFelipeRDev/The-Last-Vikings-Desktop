using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class LandBattleSkillIcon : GameObject
{
	public LandBattleSkillIcon(HEROSKILL heroskill)
	{
		Vector3 Clr = Vector3.Zero;
		landBattlePowerUpData.GetDescriptorForThisPowerUp(heroskill, 1, ref Clr, ref DrawRect);
		scale = 1f;
		SetDrawOriginToCentre();
		DrawOrigin += new Vector2(-25f, 25f);
	}

	public void DrawSkillIcon(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
	}
}
