using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TownAttackIconStarManager
{
	private TownAttackIconStar[] TownattackStars;

	public int ActiveStars;

	private Vector2 UnevenOffset;

	private Vector2 ActiveOffset;

	private static int MaximumNumberOfStars = 5;

	public TownAttackIconStarManager()
	{
		float num = 140f;
		TownattackStars = new TownAttackIconStar[5];
		UnevenOffset.X = num / 10f;
		for (int i = 0; i < TownattackStars.Length; i++)
		{
			TownattackStars[i] = new TownAttackIconStar(i, num, MaximumNumberOfStars);
		}
		UnevenOffset.X = num / (float)(MaximumNumberOfStars * 2);
	}

	public void UpdateTownAttackIconStarManager(float DeltaTime)
	{
		for (int i = 0; i < TownattackStars.Length; i++)
		{
			TownattackStars[i].UpdateTownAttackIconStar(DeltaTime);
		}
	}

	public void SetUp(TownName townname, Player player)
	{
		ActiveStars = TownRestock.GetReplenishmentLevelOutOfFive(player, townname);
		for (int i = 0; i < TownattackStars.Length; i++)
		{
			if (i < ActiveStars)
			{
				TownattackStars[i].Activate();
			}
			else
			{
				TownattackStars[i].Disable();
			}
		}
		ActiveOffset.X = UnevenOffset.X * (float)(MaximumNumberOfStars - ActiveStars);
	}

	public void DrawTownAttackIconStarManager(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha)
	{
		for (int i = 0; i < TownattackStars.Length; i++)
		{
			TownattackStars[i].DrawTownAttackIconStar(pointspritebatch, CenterOfBox + ActiveOffset, BoxAlpha);
		}
	}
}
