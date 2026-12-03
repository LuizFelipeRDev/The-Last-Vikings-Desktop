using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;

internal class CriticalManager
{
	internal static CriticalDisplayHandler criticaldisplayhandler;

	private float CriticalChance;

	private float Damage;

	private float PerfectCritical;

	private float GreatCritical;

	public void SetUp(Player player)
	{
		PerfectCritical = 0.2f;
		GreatCritical = 0.5f;
		if (criticaldisplayhandler == null)
		{
			criticaldisplayhandler = new CriticalDisplayHandler();
		}
		CriticalChance = player.playerarmy.armyinBoat.PrimaryUnit.Critical;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			CriticalChance = (int)(CriticalChance * 0.1f);
		}
		Damage = player.playerarmy.armyinBoat.PrimaryUnit.AttackDmg;
	}

	public float PlayerHitsProjectile_CalculateCritical(float DefaultDamage, Vector2 DamageLocationInWorldSpace, bool IsPet = false, bool IsAttackingVehicle = false)
	{
		if (DefaultDamage != Damage && !IsPet && !(Damage > DefaultDamage))
		{
			Damage = DefaultDamage;
		}
		float num = Damage;
		if (IsPet)
		{
			num = DefaultDamage;
		}
		int num2 = Game1.Rnd.Next(0, 100);
		CriticalType criticalType = CriticalType.NoCritical;
		if (!IsPet)
		{
			if (HeroActiveSpecialsData.PercentChanceOfMassiveDamage > 0 && Game1.Rnd.Next(0, 100) <= HeroActiveSpecialsData.PercentChanceOfMassiveDamage)
			{
				criticalType = CriticalType.HeroSpecial_MassiveDamage;
				num = getDamage(DefaultDamage, criticalType);
			}
			if (criticalType != CriticalType.HeroSpecial_MassiveDamage && num2 < (int)CriticalChance)
			{
				if (CriticalChance < (float)(int)CriticalChance * PerfectCritical)
				{
					criticalType = CriticalType.PerfectCritical;
					num = getDamage(DefaultDamage, criticalType);
				}
				else if (CriticalChance < (float)(int)CriticalChance * GreatCritical)
				{
					criticalType = CriticalType.GreatCritical;
					num = getDamage(DefaultDamage, criticalType);
				}
				else
				{
					criticalType = CriticalType.MediumCritical;
					num = getDamage(DefaultDamage, criticalType);
				}
			}
			if (IsAttackingVehicle && HeroActiveSpecialsData.PercentageExtraDamageAgainstVehiclesAndBosses > 0f)
			{
				num *= HeroActiveSpecialsData.PercentageExtraDamageAgainstVehiclesAndBosses;
				if (criticalType == CriticalType.NoCritical)
				{
					criticalType = CriticalType.VehicleMultipler;
				}
			}
			if (HeroActiveSpecialsData.ExtraDamagePerSeat > 0f)
			{
				num += HeroActiveSpecialsData.ExtraDamagePerSeat;
				if (criticalType == CriticalType.NoCritical)
				{
					criticalType = CriticalType.VehicleMultipler;
				}
			}
			if ((criticalType == CriticalType.NoCritical || criticalType == CriticalType.VehicleMultipler) && FlagSettings.UseNewRoundingForAttackUnits)
			{
				num *= 0.1f;
			}
		}
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			criticaldisplayhandler.AddDamage(DamageLocationInWorldSpace, (int)(num * 10f), criticalType);
		}
		else
		{
			criticaldisplayhandler.AddDamage(DamageLocationInWorldSpace, (int)(num * 10f), criticalType);
		}
		return num;
	}

	internal static float getDamage(float DefaultDamage, CriticalType citicaltype)
	{
		float num = DefaultDamage;
		switch (citicaltype)
		{
		case CriticalType.HeroSpecial_MassiveDamage:
			num = Math.Max(num * 4f, 25f);
			break;
		case CriticalType.PerfectCritical:
			num *= 2f;
			break;
		case CriticalType.GreatCritical:
			num *= 1.6f;
			break;
		case CriticalType.MediumCritical:
			num *= 1.3f;
			break;
		}
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			return num * 0.1f;
		}
		return num;
	}

	public void UpdateCriticalManager(float DeltaTime)
	{
		criticaldisplayhandler.UpdateDisplayHandler(DeltaTime);
	}

	public void DrawCriticalManager(SpriteBatch pointspritebatch)
	{
		criticaldisplayhandler.DrawCriticalDisplayHandler(pointspritebatch);
	}
}
