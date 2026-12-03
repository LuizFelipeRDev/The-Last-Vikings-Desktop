using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;

internal class SubWavePrimaryPowerIcon : GameObject
{
	public void SetUp(HeroSkillPrimaryType heroskillprimarytype, Vector2 LocationOfWaveIcon)
	{
		bActive = true;
		HeroSpecialsLandBattle.GetHeroSkillPrimaryTypeToString(heroskillprimarytype, ref DrawRect);
		SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
		scale = 1f;
		SetDrawOriginToCentre();
		vLocation = LocationOfWaveIcon;
		vLocation.Y -= 2f * (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void Kill()
	{
		bActive = false;
	}

	public void UpdateSubWaveIcon(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawSubWaveIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		}
	}
}
