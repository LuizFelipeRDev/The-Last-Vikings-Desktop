using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;

namespace TinyNiceVikings.TownMenu.SeasonalEvents;

internal class SeasonalReward
{
	private static GachaRevealManager gacharevealmanager;

	private static bool IsActive;

	internal static void DoReward(GachaPair gacha, Player player)
	{
		IsActive = true;
		gacharevealmanager = new GachaRevealManager(gacha, player, _WillUseLerper: false, 0f, GachaLocation.EventReward);
	}

	internal static void UpdateSeasonalReward(Player player, float DeltaTime)
	{
		if (IsActive)
		{
			if (gacharevealmanager.UpdateGachaRevealManager(DeltaTime, player))
			{
				IsActive = false;
			}
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		}
	}

	internal static void DrawReward(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			gacharevealmanager.DrawGachaRevealManager(pointspritebatch);
		}
	}
}
