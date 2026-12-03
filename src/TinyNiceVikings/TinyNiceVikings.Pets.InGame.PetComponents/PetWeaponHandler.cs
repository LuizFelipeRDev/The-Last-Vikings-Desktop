using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.Projectiles;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame.PetComponents;

internal class PetWeaponHandler
{
	public Weapon thisPetsWeaponType;

	public float ReloadTime;

	public float RateOfFire;

	public int AmmoCapacity;

	public int Ammo;

	private Vector2 OffsetForFiring;

	private float ReloadTimer;

	private float FireTimer;

	private float Damage;

	public PetWeaponHandler(float _ReloadTime, float _RateOfFire, int _AmmoCapacity, Weapon weapon, Vector2 _OffsetForFiring, PetPowerPack petpower)
	{
		Damage = petpower.Damage;
		ReloadTime = _ReloadTime;
		RateOfFire = _RateOfFire;
		AmmoCapacity = _AmmoCapacity;
		Ammo = AmmoCapacity;
		thisPetsWeaponType = weapon;
		OffsetForFiring = _OffsetForFiring;
		OffsetForFiring *= SceneData.PixelScale;
	}

	public void UpdatePetWeaponHandler(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, Vector2 ParentPetPosition)
	{
		if (Ammo < AmmoCapacity)
		{
			ReloadTimer -= DeltaTime;
			if (ReloadTimer < 0f)
			{
				Ammo = AmmoCapacity;
			}
		}
		if (TargetCalculator.SOmethingCanBeHitWithAProjectile && !TownAttackIconManager.SaviourForceTownSelectNow)
		{
			FireTimer -= DeltaTime;
			if (FireTimer < 0f && Ammo > 0)
			{
				projectilemanager.FireProjectile(ParentPetPosition + OffsetForFiring, enemyattackmanager.projectiles, WillHit: true, ingameboatmanager.ingameboatpositioncontroller.velocity, thisPetsWeaponType, -200f, 10f, Damage);
				FireTimer = RateOfFire;
				Ammo--;
				ReloadTimer = ReloadTime;
			}
		}
		else
		{
			FireTimer = 0f;
		}
	}
}
