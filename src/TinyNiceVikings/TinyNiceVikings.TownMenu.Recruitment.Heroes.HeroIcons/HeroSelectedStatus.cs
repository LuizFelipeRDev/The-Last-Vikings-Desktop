using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroSelectedStatus
{
	public bool ShowingSinglePlayer;

	public bool ShowingMultiPlayer;

	public HeroSelectedStatus(bool ScaleDownForUltraWide = false)
	{
		ShowingSinglePlayer = false;
		ShowingMultiPlayer = false;
		staticContainer.SinglePlayerSelected = new GameObject();
		staticContainer.SinglePlayerSelected.DrawRect = staticContainer.GreenTickRectangle;
		staticContainer.SinglePlayerSelected.scale = 2f;
		staticContainer.SinglePlayerSelected.SetDrawOriginToCentre();
		staticContainer.MultilayerSelected = new GameObject();
		staticContainer.MultilayerSelected.DrawRect = staticContainer.BlueTickRect;
		staticContainer.MultilayerSelected.scale = 2f;
		staticContainer.MultilayerSelected.SetDrawOriginToCentre();
		staticContainer.SinglePlayerSelected.vLocation = new Vector2(38f, -37f);
		staticContainer.MultilayerSelected.vLocation = new Vector2(38f, -7f);
		if (ScaleDownForUltraWide)
		{
			staticContainer.SinglePlayerSelected.vLocation.X *= Sengine.UltraWideSreenDownardsMultiplier;
			staticContainer.MultilayerSelected.vLocation.X *= Sengine.UltraWideSreenDownardsMultiplier;
		}
	}

	public void SetForPVPPlayerSelected()
	{
		ShowingMultiPlayer = true;
	}

	public void SetForSinglePlayerSelected()
	{
		ShowingSinglePlayer = true;
	}

	public void UpdateHeroSelectedStatus()
	{
	}

	public void DrawHeroSelectedStatus(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		float num = 0f;
		if (ShowingSinglePlayer)
		{
			staticContainer.SinglePlayerSelected.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
		if (ShowingMultiPlayer)
		{
			staticContainer.MultilayerSelected.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
	}
}
