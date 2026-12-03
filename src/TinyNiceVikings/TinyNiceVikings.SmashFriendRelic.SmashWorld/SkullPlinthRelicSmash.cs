using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Relics;

namespace TinyNiceVikings.SmashFriendRelic.SmashWorld;

internal class SkullPlinthRelicSmash : GameObject
{
	private PopLerper plerper;

	private bool UseingLerper;

	private float SpawnTimer;

	public SkullPlinthRelicSmash(bool PlayerHadRelicToSmashInSmasheeMessage, int RelicIndex, float _SpawnTimer)
	{
		SpawnTimer = _SpawnTimer;
		if (RelicIndex > -1)
		{
			DrawRect = RelicData.GetRelicRectangle((TownName)RelicIndex);
		}
		else
		{
			DrawRect = RelicData.GetRelicRectangle(TownName.England1);
			SetAllColours(Vector3.Zero);
			SetAlpha(0.8f);
		}
		vLocation = new Vector2(512f, 400f);
		scale = 4f;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		UseingLerper = true;
		plerper = new PopLerper();
	}

	public SkullPlinthRelicSmash(Player player)
	{
		DrawRect = RelicData.GetRelicRectangle((TownName)Game1.Rnd.Next(0, player.trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: true, out var _)));
		vLocation.Y = -300f;
		scale = 3f;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation.Y = -72f;
		vLocation.X = -8f;
	}

	public void DoSmash()
	{
		SoundEffectsManager.PlaySpecificSound(SoundEffectType.Lightning);
		SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
	}

	public void UpdateSkullPlinthRelicSmash(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		if (UseingLerper)
		{
			if (SpawnTimer > 0f)
			{
				SpawnTimer -= DeltaTime;
			}
			else
			{
				plerper.OnUpdate(DeltaTime);
			}
		}
	}

	public void DrawSkullPlinthRelicSmash(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (UseingLerper)
		{
			if (SpawnTimer <= 0f)
			{
				Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset + vLocation, scale * plerper.CurrentValue, 0f, DrawInToRectangle: true);
			}
		}
		else
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
		}
	}
}
