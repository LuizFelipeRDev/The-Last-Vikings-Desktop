using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Relics;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class Relic : GameObject
{
	public Relic()
	{
		if (FlagSettings.ShowCoinsOnRelicMap)
		{
			vLocation = new Vector2(0f, 35f);
		}
		else
		{
			vLocation = new Vector2(0f, 5f);
		}
		scale = SceneData.PixelScale;
	}

	public void SetUp(TownName townname, bool HasBeenEarned, bool IsBlockedForTutorial, bool ColoActive, bool HasHelthInBarricade)
	{
		DrawRect = RelicData.GetRelicRectangle(townname);
		SetAlpha(1f);
		if (!HasBeenEarned)
		{
			SetAllColours(0f, 0f, 0f);
			SetAlpha(0.7f);
		}
		else if (!ColoActive && !HasHelthInBarricade)
		{
			SetAllColours(0.5f, 0.5f, 0.5f);
		}
		else
		{
			SetAllColours(1f, 1f, 1f);
		}
		if (IsBlockedForTutorial)
		{
			DrawRect = new Rectangle(460, 38, 15, 15);
		}
		SetDrawOriginToCentre();
	}

	public void UpdateRelic(float DeltaTime, bool HasBeenEarned)
	{
	}

	public void DrawRelic(SpriteBatch pointspriyebatch, Vector2 CenterOfBox, float BoxAlpha)
	{
		Draw(pointspriyebatch, AssetContainer.SpriteSheet2, CenterOfBox);
	}
}
