using Microsoft.Xna.Framework;
using SEngine.Objects;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame.PetBehaviours;

internal class GenericFlyingEnemyBehaviour : PetBahaviourBase
{
	public GenericFlyingEnemyBehaviour(Weapon weapontouse, float _ReloadTime, float _RateOfFire, int _AmmoCapacity, Vector2 _OffsetForFiring, PetPowerPack petpower)
		: base(weapontouse, _ReloadTime, _RateOfFire, _AmmoCapacity, _OffsetForFiring, petpower)
	{
		dualsin = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 3f, SceneData.PixelScale * 3f);
	}

	public override void UpdatePetBahaviourBase(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, Vector2 ParentPetPosition)
	{
		dualsin.UpdateDualSinOscillator(DeltaTime);
		AdditionalOffsetForPet = dualsin.CurrentOffset;
		base.UpdatePetBahaviourBase(DeltaTime, projectilemanager, enemyattackmanager, ingameboatmanager, ParentPetPosition);
	}
}
