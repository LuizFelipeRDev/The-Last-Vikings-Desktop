using System;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileLoader
{
	public static void LoadProjectileData(PlayerProjectile playerProjectile, Weapon weaponType)
	{
		playerProjectile.m_ProjectileData.m_WeaponType = weaponType;
		playerProjectile.m_ProjectileData.m_AttachToBoat = true;
		switch (weaponType)
		{
		default:
			LoadProjectileData_Default(playerProjectile);
			break;
		case Weapon.BattleAxe:
			LoadProjectileData_Axe(playerProjectile);
			break;
		case Weapon.Spear:
			LoadProjectileData_Spear(playerProjectile);
			break;
		case Weapon.IronSword:
			LoadProjectileData_IronSword(playerProjectile);
			break;
		case Weapon.ShortBow:
			LoadProjectileData_ShortBow_Arrow(playerProjectile);
			break;
		case Weapon.LongBow:
			LoadProjectileData_LongBow_Arrow(playerProjectile);
			break;
		case Weapon.Hammer:
			LoadProjectileData_Hammer(playerProjectile);
			break;
		case Weapon.Dagger:
			LoadProjectileData_Dagger(playerProjectile);
			break;
		case Weapon.Mace:
			LoadProjectileData_Mace(playerProjectile);
			break;
		case Weapon.Zweihander:
			LoadProjectileData_Zweihander(playerProjectile);
			break;
		case Weapon.SteelSword:
			LoadProjectileData_SteelSword(playerProjectile);
			break;
		case Weapon.Scimitar:
			LoadProjectileData_Scimitar(playerProjectile);
			break;
		case Weapon.LeafSpear:
			LoadProjectileData_LeafSpear(playerProjectile);
			break;
		case Weapon.Glaive:
			LoadProjectileData_Glaive(playerProjectile);
			break;
		case Weapon.Atgeir:
			LoadProjectileData_Atgeir(playerProjectile);
			break;
		case Weapon.BlackAxe:
			LoadProjectileData_BlackAxe(playerProjectile);
			break;
		case Weapon.Skeggox:
			LoadProjectileData_Skeggox(playerProjectile);
			break;
		case Weapon.PurpleAxe:
			LoadProjectileData_PurpleAxe(playerProjectile);
			break;
		case Weapon.ButterflyAxe:
			LoadProjectileData_ButterflyAxe(playerProjectile);
			break;
		case Weapon.TornadoAxe:
			LoadProjectileData_TornadoAxe(playerProjectile);
			break;
		case Weapon.ArrowSword:
			LoadProjectileData_ArrowSword(playerProjectile);
			break;
		case Weapon.SquareHiltSword:
			LoadProjectileData_SquareHiltSword(playerProjectile);
			break;
		case Weapon.BlackWhiteSword:
			LoadProjectileData_BlackWhiteSword(playerProjectile);
			break;
		case Weapon.SilverBow:
			LoadProjectileData_SilverBow_Arrow(playerProjectile);
			break;
		case Weapon.WoodenBow:
			LoadProjectileData_WoodenBow_Arrow(playerProjectile);
			break;
		case Weapon.DragonBow:
			LoadProjectileData_DragonBow_Arrow(playerProjectile);
			break;
		case Weapon.CrossGoldBow:
			LoadProjectileData_CrossGoldBow_Arrow(playerProjectile);
			break;
		case Weapon.BlueMace:
			LoadProjectileData_BlueMace(playerProjectile);
			break;
		case Weapon.Tenderiser:
			LoadProjectileData_Tenderiser(playerProjectile);
			break;
		case Weapon.EV_RainbowSpear:
			LoadProjectileData_RainbowSpear(playerProjectile);
			break;
		case Weapon.EV_BlueSpear:
			LoadProjectileData_BlueSpear(playerProjectile);
			break;
		case Weapon.EV_DarkHammer:
			LoadProjectileData_DarkHammer(playerProjectile);
			break;
		case Weapon.EV_ForkSpear:
			LoadProjectileData_ForkSpear(playerProjectile);
			break;
		case Weapon.EV_GreenHammer:
			LoadProjectileData_GreenHammer(playerProjectile);
			break;
		case Weapon.EV_DinoAxe:
			LoadProjectileData_DinoAxe(playerProjectile);
			break;
		case Weapon.Gacha_GoldenLance:
			LoadProjectileData_GoldenLance(playerProjectile);
			break;
		case Weapon.Gacha_AmethystBlade:
			LoadProjectileData_AmethystBlade(playerProjectile);
			break;
		case Weapon.Gacha_ObsidianReaver:
			LoadProjectileData_ObsidianReaver(playerProjectile);
			break;
		case Weapon.Gacha_SunstoneHammer:
			LoadProjectileData_SunstoneHammer(playerProjectile);
			break;
		case Weapon.Pincer:
			LoadProjectileData_Pincer(playerProjectile);
			break;
		case Weapon.EV_VirgosAxe:
			LoadProjectileData_VirgosAxe(playerProjectile);
			break;
		case Weapon.EV_CrystalIceBlade:
			LoadProjectileData_CrystalIceBlade(playerProjectile);
			break;
		case Weapon.Gacha_WindRazor:
			LoadProjectileData_WindRazor(playerProjectile);
			break;
		case Weapon.Gacha_Thorns:
			LoadProjectileData_Thorns(playerProjectile);
			break;
		case Weapon.PET_Fireball:
			LoadProjectileData_PET_Fireball(playerProjectile);
			break;
		case Weapon.PET_GreenFireball:
			LoadProjectileData_PET_GreenFireball(playerProjectile);
			break;
		case Weapon.PET_PurpleBatAttack:
			LoadProjectileData_PET_PurpleBatAttack(playerProjectile);
			break;
		case Weapon.PET_ResidentEyeAttack:
			LoadProjectileData_PET_ResidentEyeAttack(playerProjectile);
			break;
		case Weapon.PET_FairyDust:
			LoadProjectileData_PET_FairyDust(playerProjectile);
			break;
		case Weapon.PET_FireDust:
			LoadProjectileData_PET_FireDust(playerProjectile);
			break;
		case Weapon.PET_UmbraAttack:
			LoadProjectileData_PET_UmbraAttack(playerProjectile);
			break;
		case Weapon.PET_Feather:
			LoadProjectileData_PET_Feather(playerProjectile);
			break;
		case Weapon.PET_Heart:
			LoadProjectileData_PET_Heart(playerProjectile);
			break;
		case Weapon.LB_Stone:
			LoadProjectileData_LB_Stone(playerProjectile);
			break;
		case Weapon.LB_CannonBall:
			LoadProjectileData_LB_CannonBall(playerProjectile);
			break;
		case Weapon.LB_FarmTools:
			LoadProjectileData_LB_FarmTools(playerProjectile);
			break;
		case Weapon.LB_FireArrow:
			LoadProjectileData_LB_FireArrow(playerProjectile);
			break;
		case Weapon.LB_GoldenArrow:
			LoadProjectileData_LB_GoldenArrow(playerProjectile);
			break;
		case Weapon.LB_SandWormSpit:
			LoadProjectileData_LB_SandWormSpit(playerProjectile);
			break;
		case Weapon.LB_GoldenLance:
			LoadProjectileData_LB_GoldenLance(playerProjectile);
			break;
		case Weapon.LB_Horn:
			LoadProjectileData_LB_Horn(playerProjectile);
			break;
		case Weapon.LB_Mud:
			LoadProjectileData_LB_Mud(playerProjectile);
			break;
		case Weapon.LB_BombCannon:
			LoadProjectileData_LB_BombCannon(playerProjectile);
			break;
		case Weapon.LB_PurpleFlame:
			LoadProjectileData_LB_PurpleFlame(playerProjectile);
			break;
		case Weapon.LB_SpearKnife:
			LoadProjectileData_LB_SpearKnife(playerProjectile);
			break;
		case Weapon.LB_BlueKnightWeapons:
			LoadProjectileData_LB_BlueKnightWeapons(playerProjectile);
			break;
		case Weapon.LB_RedKnightWeapons:
			LoadProjectileData_LB_RedKnightWeapons(playerProjectile);
			break;
		case Weapon.LB_Skull:
			LoadProjectileData_LB_Skull(playerProjectile);
			break;
		case Weapon.LB_Sting:
			LoadProjectileData_LB_Sting(playerProjectile);
			break;
		case Weapon.LB_EskimoHarpoons:
			LoadProjectileData_LB_EskimoHarpoons(playerProjectile);
			break;
		case Weapon.LB_Feather:
			LoadProjectileData_LB_Feather(playerProjectile);
			break;
		case Weapon.LB_Club:
			LoadProjectileData_LB_Club(playerProjectile);
			break;
		case Weapon.LB_GoldCannonBall:
			LoadProjectileData_LB_GoldCannonBall(playerProjectile);
			break;
		case Weapon.LB_BlueFireBall:
			LoadProjectileData_LB_BlueFireBall(playerProjectile);
			break;
		case Weapon.LB_FireBall:
			LoadProjectileData_LB_FireBall(playerProjectile);
			break;
		case Weapon.LB_ShrineWeapons:
			LoadProjectileData_LB_ShrineWeapons(playerProjectile);
			break;
		case Weapon.LB_GoldenCommanderWeapon:
			LoadProjectileData_LB_GoldenCommanderWeapon(playerProjectile);
			break;
		case Weapon.LB_TreeBranch:
			LoadProjectileData_LB_TreeBranch(playerProjectile);
			break;
		case Weapon.LB_DwarfHammer:
			LoadProjectileData_LB_DwarfHammer(playerProjectile);
			break;
		case Weapon.LB_Mushroom:
			LoadProjectileData_LB_Mushroom(playerProjectile);
			break;
		case Weapon.EV_Roses:
			LoadProjectileData_EV_Roses(playerProjectile);
			break;
		case Weapon.LB_PoopMud:
			LoadProjectileData_LB_PoopMud(playerProjectile);
			break;
		}
	}

	public static void LoadProjectileData_Default(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.scaleVarianceX = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.scaleVarianceY = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.6f, 0.5f, 0.4f, 0.6f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.6f, 0.5f, 0.4f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 100f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = (float)Math.PI * 3f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 800f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 900f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.18f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1013, 85, 11, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_Spear(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(20f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.8f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(896, 69, 15, 3);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_Axe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(976, 65, 15, 12);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitude = 2f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(976, 65, 15, 12);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_Hammer(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(928, 65, 15, 11);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitude = 2f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 500f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange(10.995575f, (float)Math.PI * 6f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.33f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(928, 65, 15, 11);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_DarkHammer(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(8, 446, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-10f, 10f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 434, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController2.m_ParticleSystem.emissionRate = 4;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-20f, 20f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 500f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange(17.27876f, (float)Math.PI * 7f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.33f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(492, 260, 13, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_GreenHammer(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(24, 444, 11, 5);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.2f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.6f, 1f, 0.6f, 0.6f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.7f, 1f, 0.3f, 0.4f), particleSystemController.m_ParticleSystem.lifetime * 2f / 3f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.8f, 0.3f, 0.2f), particleSystemController.m_ParticleSystem.lifetime * 5f / 6f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 500f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange(17.27876f, (float)Math.PI * 7f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.33f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(494, 266, 11, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_Mace(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(959, 66, 14, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 475f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = (float)Math.PI * 2f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.33f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(959, 66, 14, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_IronSword(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(1007, 67, 16, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.2f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.2f, 0.2f, 0.2f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 300f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = (float)Math.PI * 3f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.18f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1007, 67, 16, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_Zweihander(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(984, 78, 21, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.048f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(984, 78, 21, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_SteelSword(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(1006, 75, 18, 9);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.9f, 0.7f, 0.3f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.2f, 0.2f, 0.2f, 0.4f), 0.2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.2f, 0.2f, 0.2f, 0.2f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 500f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = (float)Math.PI * 3f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.18f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1006, 75, 18, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_Scimitar(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(7, 430, 1, 2);
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(20f, 2f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange(10.995575f, (float)Math.PI * 6f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.33f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(912, 68, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_ShortBow_Arrow(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(992, 71, 14, 5);
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.2f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = 0f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 950f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.DrawRect = new Rectangle(992, 71, 14, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LongBow_Arrow(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(992, 65, 14, 5);
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.2f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = 0f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 950f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.DrawRect = new Rectangle(992, 65, 14, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_Dagger(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.scale = 10f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 100f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1050f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.3f;
		playerProjectile.DrawRect = new Rectangle(944, 67, 14, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.DrawOrigin.X -= (float)playerProjectile.DrawRect.Width * 0.5f;
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_LeafSpear(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(10, 434, 5, 3);
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.scaleVarianceX = Tuple.Create(-2f, 2f);
		particleSystemController.m_ParticleSystem.scaleVarianceY = Tuple.Create(-2f, 2f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 1f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, (float)Math.PI);
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = 0f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSecVariance = Tuple.Create((float)Math.PI * -2f, (float)Math.PI * 2f);
		particleSystemController.m_ParticleSystem.gravityMultiplier = 0f;
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 3f / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 3f / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-100f, 100f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitude = 50f;
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-20f, 20f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(Color.LawnGreen.ToVector3(), 0f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(Color.LawnGreen.ToVector3(), 1f), 0.2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(Vector4.Zero, particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 600f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 650f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(896, 73, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_Glaive(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(20f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.2f, 0.4f, 0.2f, 0.8f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.5f, 0.7f, 0.5f, 0.7f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(896, 79, 15, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_ForkSpear(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 2.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(20f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.7f, 0.4f, 0.8f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.7f, 0.4f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, -1.5f));
		particleSystemController2.m_ParticleSystem.vInitialScale = new Vector2(20f, 2f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.7f, 0.4f, 0.8f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.7f, 0.4f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(505, 272, 16, 3);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_RainbowSpear(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(4, 430, 1, 6);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(20f, 1.5f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.8f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(896, 69, 15, 3);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_BlueSpear(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(8, 446, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2.5f;
		particleSystemController.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.5f, 0.5f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.5f, 0.5f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-10f, 10f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(506, 266, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_Atgeir(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(896, 84, 15, 4);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.048f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitude = 2f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.3f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.75f;
		playerProjectile.DrawRect = new Rectangle(896, 84, 15, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_BlackAxe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(0, 438, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2.5f;
		particleSystemController.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-20f, 20f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 434, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2.5f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController2.m_ParticleSystem.emissionRate = 4;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-40f, 40f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(935, 55, 11, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_DinoAxe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(14, 438, 9, 9);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 4f;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI * 8f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(28, 430, 7, 7);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 1f;
		particleSystemController2.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController2.m_ParticleSystem.emissionRate = 4;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-40f, 40f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(866, 87, 11, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_Skeggox(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(16, 430, 11, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.4f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.048f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI * 5f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 0.2f, 0.6f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.6f, 0.2f, 0.6f), particleSystemController.m_ParticleSystem.lifetime / 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(931, 86, 11, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_PurpleAxe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(14, 438, 9, 9);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 4f;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI * 8f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(907, 58, 13, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_ButterflyAxe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(4, 438, 6, 6);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-50f, -20f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(-1.5f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.5f, 0.9f, 1f, 1f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.4f, 0.8f, 0.9f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(921, 57, 13, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_TornadoAxe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(0, 430, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0f, 2f));
		particleSystemController.m_ParticleSystem.scale = 3.5f;
		particleSystemController.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI * -5f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-5f, 5f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.6f, 0.6f, 0.6f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.6f, 0.6f, 0.6f, 0.7f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 430, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(2f, 0f));
		particleSystemController2.m_ParticleSystem.scale = 3.5f;
		particleSystemController2.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI * -5f;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController2.m_ParticleSystem.rotationVariance = Tuple.Create(-5f, 5f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.3f, 0.3f, 0.3f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.3f, 0.3f, 0.3f, 0.5f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(943, 86, 17, 8);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_ArrowSword(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(997, 86, 15, 5);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.2f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.048f;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI * 3f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(997, 86, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_SquareHiltSword(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(979, 86, 16, 5);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.1f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(979, 86, 16, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_BlackWhiteSword(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(0, 434, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2.5f;
		particleSystemController.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-35f, 35f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 442, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2.5f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.2f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 200f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = (float)Math.PI * 3f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.18f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(961, 81, 16, 12);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_SilverBow_Arrow(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(25f, 3f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.7f, 0.7f, 0.7f, 1f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.9f, 0.9f, 0.9f, 1f), particleSystemController.m_ParticleSystem.lifetime / 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.9f, 0.9f, 0.9f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 442, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2.5f;
		particleSystemController2.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController2.m_ParticleSystem.emissionRate = 2;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 3f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 3f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 1f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = 0f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.DrawRect = new Rectangle(944, 80, 16, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_WoodenBow_Arrow(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(25f, 3f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / particleSystemController.m_ParticleSystem.lifetime;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.5f, 0.4f, 0.2f, 0.8f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.5f, 0.4f, 0.2f, 0.6f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = 0f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.DrawRect = new Rectangle(881, 85, 14, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_DragonBow_Arrow(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(11, 438, 1, 6);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(25f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.5f, 0.4f, 0.2f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.5f, 0.4f, 0.2f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = 0f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.DrawRect = new Rectangle(866, 79, 14, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_CrossGoldBow_Arrow(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(0, 446, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2.5f;
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-35f, 35f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(4, 446, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2.5f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.3f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-20f, 20f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = 0f;
		playerProjectile.m_ProjectileData.m_MinSpeed = 900f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.DrawRect = new Rectangle(881, 79, 14, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_BlueMace(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(24, 438, 15, 5);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.2f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.4f, 0.5f, 1f, 0.7f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.4f, 1f, 0.4f, 0.5f), particleSystemController.m_ParticleSystem.lifetime * 2f / 3f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(0.8f, 0.8f, 0.3f, 0.3f), particleSystemController.m_ParticleSystem.lifetime * 5f / 6f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 3f, (float)Math.PI * 5f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(896, 89, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_Tenderiser(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(932, 77, 10, 8);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(932, 77, 10, 8);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_GoldenLance(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(24, 450, 7, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 1.5f;
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-35f, 35f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 100f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(960, 76, 15, 3);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_AmethystBlade(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(28, 430, 7, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-35f, 35f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 0.2f, 0.2f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 300f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(912, 74, 15, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_ObsidianReaver(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(366, 452, 9, 9);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 3f;
		particleSystemController.m_ParticleSystem.lifetime = 0.4f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.8f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(4, 446, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.7f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 7f, (float)Math.PI * 12f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(947, 55, 17, 11);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_SunstoneHammer(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(0, 446, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.6f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-35f, 35f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 0.2f, 0.2f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(32, 450, 7, 7);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(965, 53, 14, 11);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_Pincer(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(1008, 61, 16, 5);
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(2f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(21, 432, 2, 1);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 3f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1008, 61, 16, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Knife();
	}

	public static void LoadProjectileData_VirgosAxe(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(24, 450, 7, 7);
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(2f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(366, 430, 21, 21);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_CrystalIceBlade(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(8, 450, 7, 7);
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(2f, 2f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 442, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 3f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(944, 73, 14, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Spear();
	}

	public static void LoadProjectileData_WindRazor(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(14, 438, 2, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(20f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 450, 7, 7);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2.5f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(915, 89, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_Thorns(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(413, 431, 11, 5);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.vInitialScale = new Vector2(4f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 442, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2.5f;
		particleSystemController2.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1500f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1600f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(675, 350, 15, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_PET_Fireball(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(5, 446, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		ParticleSystemController particleSystemController2 = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController2);
		ParticleSystem particleSystem2 = particleSystemController2.m_ParticleSystem;
		particleSystemController2.m_AllowRotation = true;
		particleSystemController2.m_ParticleSystem.drawRect = new Rectangle(0, 446, 3, 3);
		particleSystemController2.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController2.m_ParticleSystem.scale = 2f;
		particleSystemController2.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController2.m_ParticleSystem.emissionRate = 3;
		particleSystemController2.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController2.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController2.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.X / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController2.m_ParticleSystem.vInitialScale.Y / (particleSystemController2.m_ParticleSystem.lifetime * 2f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController2.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController2.m_ParticleSystem.lifetime);
		particleSystemController2.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController2);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(637, 367, 16, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_PET_GreenFireball(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(12, 446, 3, 3);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1001, 591, 16, 8);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_PET_PurpleBatAttack(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(28, 430, 7, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 1f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.9f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 80f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 800f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 900f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(608, 355, 7, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_PET_ResidentEyeAttack(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(709, 350, 6, 6);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.016f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitude = 2f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(709, 350, 6, 6);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_PET_FairyDust(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(24, 450, 7, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(581, 390, 5, 13);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_PET_FireDust(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(32, 450, 7, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2.5f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 8f, (float)Math.PI * 12f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(581, 404, 5, 11);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_PET_UmbraAttack(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(8, 450, 7, 7);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 3;
		particleSystemController.m_ParticleSystem.incrementOfRotationPerSec = (float)Math.PI;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-30f, 30f);
		particleSystemController.m_ParticleSystem.incrementOfScaleXPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.X / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.incrementOfScaleYPerSec = 0f - particleSystemController.m_ParticleSystem.vInitialScale.Y / (particleSystemController.m_ParticleSystem.lifetime * 2f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(610, 391, 7, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_PET_Feather(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = true;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(691, 351, 17, 5);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 1;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.3f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1000f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(691, 351, 17, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_PET_Heart(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(891, 101, 7, 6);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.scale = 2f;
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.scaleVariance = Tuple.Create(-1f, 1f);
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-50f, -20f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(-1.5f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 0.8f, 1f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(891, 101, 7, 6);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_Stone(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(880, 63, 15, 15);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_CannonBall(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(869, 108, 11, 11);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_FarmTools(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		int num = Game1.Rnd.Next(0, 2);
		if (num == 1)
		{
			playerProjectile.DrawRect = new Rectangle(891, 48, 13, 5);
		}
		else
		{
			playerProjectile.DrawRect = new Rectangle(892, 54, 12, 8);
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_FireArrow(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(864, 125, 16, 7);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_GoldenArrow(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(870, 96, 18, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_SandWormSpit(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(723, 351, 15, 12);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_GoldenLance(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(388, 430, 24, 13);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_Horn(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(869, 120, 11, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_Mud(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(473, 190, 15, 12);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_BombCannon(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(452, 188, 18, 14);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_PurpleFlame(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(620, 367, 16, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_SpearKnife(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(835, 123, 28, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_BlueKnightWeapons(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		switch (Game1.Rnd.Next(0, 3))
		{
		case 1:
			playerProjectile.DrawRect = new Rectangle(553, 40, 26, 3);
			break;
		case 2:
			playerProjectile.DrawRect = new Rectangle(580, 48, 20, 5);
			break;
		default:
			playerProjectile.DrawRect = new Rectangle(552, 44, 27, 9);
			break;
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_RedKnightWeapons(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		switch (Game1.Rnd.Next(0, 3))
		{
		case 1:
			playerProjectile.DrawRect = new Rectangle(653, 47, 28, 6);
			break;
		case 2:
			playerProjectile.DrawRect = new Rectangle(682, 47, 27, 6);
			break;
		default:
			playerProjectile.DrawRect = new Rectangle(552, 44, 27, 9);
			break;
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_Skull(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		int num = Game1.Rnd.Next(0, 2);
		if (num == 1)
		{
			playerProjectile.DrawRect = new Rectangle(912, 79, 7, 7);
		}
		else
		{
			playerProjectile.DrawRect = new Rectangle(861, 97, 7, 7);
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_Sting(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(858, 118, 10, 4);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_EskimoHarpoons(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		switch (Game1.Rnd.Next(0, 3))
		{
		case 1:
			playerProjectile.DrawRect = new Rectangle(723, 395, 21, 3);
			break;
		case 2:
			playerProjectile.DrawRect = new Rectangle(581, 381, 26, 5);
			break;
		default:
			playerProjectile.DrawRect = new Rectangle(581, 387, 19, 2);
			break;
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_Feather(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(691, 351, 17, 5);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_Club(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1010, 648, 14, 18);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_GoldCannonBall(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(888, 264, 8, 8);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_BlueFireBall(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(622, 659, 26, 14);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_FireBall(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(919, 648, 29, 18);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_ShrineWeapons(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		int num = Game1.Rnd.Next(0, 2);
		if (num == 1)
		{
			playerProjectile.DrawRect = new Rectangle(772, 62, 23, 4);
		}
		else
		{
			playerProjectile.DrawRect = new Rectangle(772, 67, 23, 3);
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_GoldenCommanderWeapon(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(414, 439, 20, 17);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_TreeBranch(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(1006, 52, 18, 8);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}

	public static void LoadProjectileData_LB_DwarfHammer(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(584, 436, 16, 21);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_Mushroom(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		int num = Game1.Rnd.Next(0, 2);
		if (num == 1)
		{
			playerProjectile.DrawRect = new Rectangle(678, 40, 7, 7);
		}
		else
		{
			playerProjectile.DrawRect = new Rectangle(686, 40, 7, 7);
		}
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_EV_Roses(PlayerProjectile playerProjectile)
	{
		ParticleSystemController particleSystemController = ParticleSystemControllerManager.Singleton.CreateParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(particleSystemController);
		ParticleSystem particleSystem = particleSystemController.m_ParticleSystem;
		particleSystemController.m_AllowRotation = false;
		particleSystemController.m_ParticleSystem.drawRect = new Rectangle(964, 654, 14, 14);
		particleSystemController.m_ParticleSystem.scale = 1f;
		particleSystemController.m_ParticleSystem.scaleVariance = Tuple.Create(0f, 0f);
		particleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		particleSystemController.m_ParticleSystem.lifetime = 0.5f;
		particleSystemController.m_ParticleSystem.emissionRate = 2;
		particleSystemController.m_ParticleSystem.emissionInterval = 0.032f;
		particleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(-0.9f, 0.9f);
		particleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(-50f, -20f);
		particleSystemController.m_ParticleSystem.rotationVariance = Tuple.Create(-1.5f, 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 0.8f, 1f), 0f);
		particleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.5f), particleSystemController.m_ParticleSystem.lifetime);
		particleSystemController.m_ParentReference = playerProjectile;
		playerProjectile.m_ParticleSystemControllerList.Add(particleSystemController);
		playerProjectile.m_ProjectileData.m_Mass = 400f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 5f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1300f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1400f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(964, 654, 14, 14);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Axe();
	}

	public static void LoadProjectileData_LB_PoopMud(PlayerProjectile playerProjectile)
	{
		playerProjectile.m_ProjectileData.m_Mass = 50f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = UtilityFunction.GetRandomFloatRange((float)Math.PI * 4f, (float)Math.PI * 8f);
		playerProjectile.m_ProjectileData.m_MinSpeed = 1100f;
		playerProjectile.m_ProjectileData.m_MaxSpeed = 1200f;
		playerProjectile.m_ProjectileData.m_TimeToHit = 0.5f;
		playerProjectile.Rotation = (float)(Game1.Rnd.NextDouble() * 2.0 * Math.PI);
		playerProjectile.DrawRect = new Rectangle(899, 648, 16, 9);
		playerProjectile.SetDrawOriginToCentre();
		playerProjectile.m_ProjectileBehavior = new ProjectileBehavior_Arrow();
	}
}
