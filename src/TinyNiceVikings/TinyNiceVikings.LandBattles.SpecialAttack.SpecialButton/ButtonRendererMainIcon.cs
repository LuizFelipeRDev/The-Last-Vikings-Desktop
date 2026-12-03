using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class ButtonRendererMainIcon : GameObject
{
	private bool IsASkill;

	public ButtonRendererMainIcon(HEROSKILL heroskill)
	{
		if (heroskill == HEROSKILL.None)
		{
			IsASkill = false;
		}
		else
		{
			IsASkill = true;
		}
		DrawRect = HeroSpecialsLandBattle.GetSpecialDrawRect(heroskill);
		scale = 2f;
		SetDrawOriginToCentre();
		SetActive(IsActie: false);
	}

	public void SetActive(bool IsActie)
	{
		if (IsActie)
		{
			SetAllColours(1f, 1f, 1f);
		}
		else
		{
			SetAllColours(0.3f, 0.3f, 0.3f);
		}
	}

	public bool UpdateButtonRendererMainIcon(Player player, float DeltaTime, Vector2 Offset, bool CanBeTapped)
	{
		bool result = false;
		if (CanBeTapped && IsASkill && player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width + 2, DrawRect.Height + 2, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawButtonRendererMainIcon(SpriteBatch pointspritebatrch, Vector2 Offset)
	{
		if (IsASkill)
		{
			Draw(pointspritebatrch, AssetContainer.UISheetThree, Offset);
		}
	}
}
