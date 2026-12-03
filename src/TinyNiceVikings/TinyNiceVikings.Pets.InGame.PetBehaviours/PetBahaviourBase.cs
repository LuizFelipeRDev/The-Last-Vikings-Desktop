using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Objects;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Pets.InGame.PetComponents;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame.PetBehaviours;

internal class PetBahaviourBase
{
	public Vector2 AdditionalOffsetForPet;

	public DualSinOscillator dualsin;

	private PetWeaponHandler petweaponhandler;

	public PetBahaviourBase(Weapon weapon, float _ReloadTime, float _RateOfFire, int _AmmoCapacity, Vector2 _OffsetForFiring, PetPowerPack petpower)
	{
		petweaponhandler = new PetWeaponHandler(_ReloadTime, _RateOfFire, _AmmoCapacity, weapon, _OffsetForFiring, petpower);
	}

	public virtual void UpdatePetBahaviourBase(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, Vector2 ParentPetPosition)
	{
		petweaponhandler.UpdatePetWeaponHandler(DeltaTime, projectilemanager, enemyattackmanager, ingameboatmanager, ParentPetPosition + AdditionalOffsetForPet);
	}

	public virtual void DrawPetBahaviourBase(SpriteBatch pointspritebatch, Vector2 PositionInWorldSpace)
	{
	}
}
