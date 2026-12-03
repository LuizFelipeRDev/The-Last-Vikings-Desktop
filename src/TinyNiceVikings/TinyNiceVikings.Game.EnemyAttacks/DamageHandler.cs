using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class DamageHandler : GameObject
{
	public float Health;

	private LerpHandler_Float lerperforscale;

	private string TexttoDraw;

	public EnemyProjectileType projectiletype;

	private float CoolDownTimer;

	public void ResetDamageHandler(EnemyProjectileType _projectiletype)
	{
		projectiletype = _projectiletype;
		lerperforscale = new LerpHandler_Float();
		Health = EnemyProjectileData.GetHealthForThisPorjectile(projectiletype);
		Health *= WaveWrapManager.DamageMultiplier;
		Health += WaveWrapManager.ExtraHealthToAddToBaseValue;
		lerperforscale.SetLerp(SetStartingSize: true, 1f, 1f, 1f);
		TexttoDraw = Health.ToString() ?? "";
		CoolDownTimer = 0f;
		SetAlpha(AlphaTargetOnly: true, 0f, 1f, 1f);
	}

	public bool DoHit(Vector2 ParentPos, float DamageForSpecial = -1f, float CoolDownTimeForSpecial = 1f, float OverrideProjectileDamage = -1f)
	{
		bool result = false;
		lerperforscale.SetLerp(SetStartingSize: true, Math.Min(3f, lerperforscale.Value + 0.3f), 1f, 3f);
		SetColours(TargetColoursOnly: false, 0.1f, 1f, 0f, 0f, 0f, 1f, 0f);
		if (DamageForSpecial < 0f)
		{
			bool isPet = true;
			if (OverrideProjectileDamage == -1f)
			{
				OverrideProjectileDamage = ProjectileManager.CurrentProjectileDamage;
				isPet = false;
			}
			Health -= GameManager.criticalmanager.PlayerHitsProjectile_CalculateCritical(OverrideProjectileDamage, vLocation + ParentPos, isPet);
		}
		else if (CoolDownTimer <= 0f)
		{
			Health -= DamageForSpecial;
			CoolDownTimer = CoolDownTimeForSpecial;
		}
		TexttoDraw = Health.ToString() ?? "";
		if (Health <= 0f)
		{
			result = true;
			SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
			TexttoDraw = "DESTROYED";
			lerperforscale.SetLerp(SetStartingSize: false, 1f, 1f, 3f);
			SetColours(TargetColoursOnly: false, 0.1f, 1f, 0f, 0f, 1f, 0f, 0f);
		}
		return result;
	}

	public void UpdateDamageHandler(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		if (CoolDownTimer >= 0f)
		{
			CoolDownTimer -= DeltaTime;
		}
	}

	public void DrawDamageHandler(SpriteBatch pointspritebatch, Vector2 ParentLocationInWorldSpace)
	{
		if (Health <= 0f)
		{
			ParentLocationInWorldSpace = RenderMath.TranslateWorldSpaceToScreenSpace(ParentLocationInWorldSpace);
			ParentLocationInWorldSpace.Y -= 10f;
			TextFunctions.DrawJustifiedText(TexttoDraw, 4f * lerperforscale.Value, ParentLocationInWorldSpace, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		}
	}
}
