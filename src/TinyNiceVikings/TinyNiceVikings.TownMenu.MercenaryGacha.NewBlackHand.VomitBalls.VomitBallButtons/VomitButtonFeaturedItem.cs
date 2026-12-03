using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;

internal class VomitButtonFeaturedItem
{
	private GameObject icon;

	private GameObject SpinningIconBG;

	private bool WillCycle;

	private int LastChoice;

	private float NewOneTimer;

	private GachaPair refgp;

	private Texture2D texturetodraw;

	public VomitButtonFeaturedItem(GachaPair gachapair, Player player)
	{
		LastChoice = -1;
		refgp = gachapair;
		WillCycle = true;
		icon = new GameObject();
		SetItem(player);
	}

	private void SetItem(Player player)
	{
		if (WillCycle)
		{
			icon.DrawRect = FeaturedItemData.GetItemsRectangle(refgp, ref WillCycle, player, ref LastChoice, ref texturetodraw);
			icon.SetDrawOriginToCentre();
			icon.SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 1f);
			NewOneTimer = 2f;
			icon.scale = 4f;
			GACHATYPE gachaType = refgp.GetGachaType();
			if (gachaType == GACHATYPE.Hero || gachaType == GACHATYPE.Weapon || gachaType == GACHATYPE.RareWeapon || gachaType == GACHATYPE.WeaponOrHero)
			{
				icon.scale = 3f;
			}
			icon.scale *= Sengine.UltraWideSreenDownardsMultiplier;
		}
	}

	public void UpdateVomitButtonFeaturedItem(float DeltaTime, Player player)
	{
		if (NewOneTimer > 0f)
		{
			NewOneTimer -= DeltaTime;
		}
		else if (WillCycle)
		{
			if (icon.fTargetAlpha > 0.1f)
			{
				icon.SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
			}
			else if (icon.fAlpha == 0f)
			{
				SetItem(player);
			}
		}
		icon.UpdateColours(DeltaTime);
	}

	public void DrawVomitButtonFeaturedItem(SpriteBatch pointspritebatch, Vector2 Position)
	{
		icon.vLocation.Y = -45f * Sengine.UltraWideSreenDownardsMultiplier;
		icon.Draw(pointspritebatch, texturetodraw, Position);
	}
}
