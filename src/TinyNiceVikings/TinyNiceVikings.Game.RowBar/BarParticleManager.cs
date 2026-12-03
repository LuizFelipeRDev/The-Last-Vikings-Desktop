using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.HeroSpecials;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.RowBar.DrawableBar;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.RowBar;

internal class BarParticleManager
{
	private List<ExplodingThing> explodingthings;

	private float SpawnTimer;

	public BarParticleManager()
	{
		explodingthings = new List<ExplodingThing>();
		for (int i = 0; i < 100; i++)
		{
			ExplodingThing item = new ExplodingThing(Game1.WHitePixelRect, Game1.Rnd);
			explodingthings.Add(item);
		}
	}

	public void DoEvent(TargetZone targetzone, float XOffsetForThisZone, int targetzonepowerlevel)
	{
		float y = -40f;
		if (Game1.IsPlayingLandBattle)
		{
			y = 0f;
		}
		if (targetzone == TargetZone.NormalRow || targetzone == TargetZone.UpgradedEasyRow_NowMedium)
		{
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, -40f), Game1.Rnd.Next(40, 45), new Vector3(0.8f, 0.8f, 1f));
			return;
		}
		if (targetzone == TargetZone.PerfectRow || targetzone == TargetZone.UpgradedNormalRow_NowPerfect)
		{
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, -40f), Game1.Rnd.Next(60, 70), new Vector3(0.6f, 1f, 0.8f));
			return;
		}
		switch (targetzone)
		{
		case TargetZone.EasyRow:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, -40f), Game1.Rnd.Next(20, 25), new Vector3(0.5f, 0.3f, 1f));
			break;
		case TargetZone.Arrows:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, -40f), Game1.Rnd.Next(40, 45), new Vector3(1f, 0.5f, 0.3f));
			break;
		case TargetZone.HeroSpecial_TeleportToNextCity:
			if (HeroActiveSpecialsData.TeleportToNextCity_ChanceOf > 0)
			{
				HeroSpecialsManager.WaitingToTeleportToNextTown = true;
			}
			break;
		case TargetZone.heroSpecial_MerchantSUpport_Barry__SWEEP:
			HeroSpecialsManager.ActivateNewHeroSkill(HEROSKILL.MerchantSUpport_Barry__SWEEP, targetzonepowerlevel);
			break;
		case TargetZone.Special_ThorLightning:
			HeroSpecialsManager.ActivateNewHeroSkill(HEROSKILL.LightningSpecialAttack_LB, targetzonepowerlevel);
			break;
		case TargetZone.LandBattle_ExtraAttack:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, y), Game1.Rnd.Next(40, 41), new Vector3(0.76862746f, 0f, 0f));
			break;
		case TargetZone.LandBattle_ExtraCritical:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, y), Game1.Rnd.Next(40, 41), new Vector3(0.78039217f, 0.6509804f, 0f));
			break;
		case TargetZone.LandBattle_ExtraEvade:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, y), Game1.Rnd.Next(40, 41), new Vector3(24f / 85f, 0.7137255f, 0f));
			break;
		case TargetZone.LandBattle_ExtraBarSpeed:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, y), Game1.Rnd.Next(40, 41), new Vector3(0.75686276f, 41f / 85f, 0f));
			break;
		case TargetZone.LandBattle_ReplenishATroop:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, y), Game1.Rnd.Next(40, 41), new Vector3(0f, 0.6431373f, 0.75686276f));
			break;
		case TargetZone.LandBattle_Special:
			SpawnParticle(RowButton.BTNPos + new Vector2((float)Game1.Rnd.Next(-20, 20) + XOffsetForThisZone, y), Game1.Rnd.Next(40, 41), new Vector3(0.6901961f, 0f, 0.75686276f));
			break;
		}
	}

	public void UpdateBarParticleManager(float CurrentXOffset, bool ButtonIsHeld, float DeltaTime)
	{
		if (SpawnTimer > 0f && ButtonIsHeld)
		{
			SpawnTimer -= DeltaTime;
			if (SpawnTimer <= 0f)
			{
				DoSpwanForButton();
			}
		}
		else if (ButtonIsHeld)
		{
			DoSpwanForButton();
		}
		for (int i = 0; i < explodingthings.Count; i++)
		{
			explodingthings[i].updateExplodingShit(DeltaTime);
		}
	}

	private void DoSpwanForButton()
	{
		SpawnTimer = Game1.Rnd.Next(0, 100);
		SpawnTimer *= 0.001f;
		SpawnParticle(RowButton.BTNPos + new Vector2(Game1.Rnd.Next(-20, 20), -40f), Game1.Rnd.Next(1, 5), Vector3.One);
	}

	public void SpawnParticle(Vector2 SpawnPosition, int NumberToSpawn, Vector3 Colour, float StartingAlpha = 1f)
	{
		for (int i = 0; i < explodingthings.Count; i++)
		{
			if (NumberToSpawn > 0 && !explodingthings[i].bActive)
			{
				NumberToSpawn--;
				explodingthings[i].SpawnExplodingShit(SpawnPosition, new Vector2(0f, 10f), Game1.Rnd, 6f, 12f, 600f, 700f, 250f, -100, 30);
				explodingthings[i].SetAlpha(AlphaTargetOnly: false, 0.6f, StartingAlpha, 0f);
				explodingthings[i].SetAllColours(Colour.X, Colour.Y, Colour.Z);
			}
		}
	}

	public void DrawBarParticleManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < explodingthings.Count; i++)
		{
			explodingthings[i].DrawExplodingThing(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero);
		}
	}
}
