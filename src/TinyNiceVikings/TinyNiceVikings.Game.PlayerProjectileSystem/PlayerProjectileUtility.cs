using System;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class PlayerProjectileUtility
{
	public static bool Check_ThrowableWeapon(Weapon weaponType)
	{
		return weaponType == Weapon.BattleAxe || weaponType == Weapon.Dagger || weaponType == Weapon.ShortBow || weaponType == Weapon.LongBow || weaponType == Weapon.Hammer || weaponType == Weapon.IronSword || weaponType == Weapon.Mace || weaponType == Weapon.Scimitar || weaponType == Weapon.Spear || weaponType == Weapon.SteelSword || weaponType == Weapon.Zweihander || weaponType == Weapon.LeafSpear || weaponType == Weapon.Glaive || weaponType == Weapon.Atgeir || weaponType == Weapon.BlackAxe || weaponType == Weapon.Skeggox || weaponType == Weapon.PurpleAxe || weaponType == Weapon.ButterflyAxe || weaponType == Weapon.TornadoAxe || weaponType == Weapon.ArrowSword || weaponType == Weapon.SquareHiltSword || weaponType == Weapon.BlackWhiteSword || weaponType == Weapon.SilverBow || weaponType == Weapon.WoodenBow || weaponType == Weapon.DragonBow || weaponType == Weapon.CrossGoldBow || weaponType == Weapon.BlueMace || weaponType == Weapon.Tenderiser || weaponType == Weapon.EV_RainbowSpear || weaponType == Weapon.EV_BlueSpear || weaponType == Weapon.EV_DarkHammer || weaponType == Weapon.EV_ForkSpear || weaponType == Weapon.EV_GreenHammer || weaponType == Weapon.EV_DinoAxe || weaponType == Weapon.Gacha_GoldenLance || weaponType == Weapon.Gacha_AmethystBlade || weaponType == Weapon.Gacha_ObsidianReaver || weaponType == Weapon.Gacha_SunstoneHammer || weaponType == Weapon.Pincer || weaponType == Weapon.EV_VirgosAxe || weaponType == Weapon.EV_CrystalIceBlade || weaponType == Weapon.Gacha_WindRazor || weaponType == Weapon.Gacha_Thorns || weaponType == Weapon.PET_Fireball || weaponType == Weapon.LB_Stone || weaponType == Weapon.LB_CannonBall || weaponType == Weapon.LB_FarmTools || weaponType == Weapon.LB_FireArrow || weaponType == Weapon.LB_GoldenArrow || weaponType == Weapon.LB_SandWormSpit || weaponType == Weapon.LB_GoldenLance || weaponType == Weapon.LB_Horn || weaponType == Weapon.LB_Mud || weaponType == Weapon.LB_BombCannon || weaponType == Weapon.LB_PurpleFlame || weaponType == Weapon.LB_SpearKnife || weaponType == Weapon.LB_BlueKnightWeapons || weaponType == Weapon.LB_RedKnightWeapons || weaponType == Weapon.LB_Skull || weaponType == Weapon.LB_Sting || weaponType == Weapon.LB_EskimoHarpoons || weaponType == Weapon.LB_Feather || weaponType == Weapon.LB_Club || weaponType == Weapon.LB_GoldCannonBall || weaponType == Weapon.LB_BlueFireBall || weaponType == Weapon.LB_FireBall || weaponType == Weapon.LB_ShrineWeapons || weaponType == Weapon.LB_GoldenCommanderWeapon || weaponType == Weapon.LB_TreeBranch || weaponType == Weapon.LB_DwarfHammer || weaponType == Weapon.LB_Mushroom || weaponType == Weapon.PET_GreenFireball || weaponType == Weapon.PET_PurpleBatAttack || weaponType == Weapon.PET_ResidentEyeAttack || weaponType == Weapon.PET_FairyDust || weaponType == Weapon.PET_FireDust || weaponType == Weapon.PET_UmbraAttack || weaponType == Weapon.PET_Feather || weaponType == Weapon.PET_Heart || weaponType == Weapon.EV_Roses || weaponType == Weapon.LB_PoopMud;
	}

	public static void AimProjectile(Vector2 targetLocation, Vector2 targetVelocity, PlayerProjectile playerProjectile)
	{
		float randomFloatRange = UtilityFunction.GetRandomFloatRange(playerProjectile.m_ProjectileData.m_MinSpeed, playerProjectile.m_ProjectileData.m_MaxSpeed);
		Vector2 vector = targetLocation - playerProjectile.vLocation;
		float num = vector.Length();
		vector.Normalize();
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		Vector2 vector3 = new Vector2(Vector2.Dot(targetVelocity, vector2), Vector2.Dot(targetVelocity, vector));
		float y = (float)Math.Sqrt(randomFloatRange * randomFloatRange - vector3.X * vector3.X);
		Vector2 vector4 = new Vector2(vector3.X, y);
		float num2 = vector4.Y - vector3.Y;
		float num3 = num / num2;
		playerProjectile.m_Velocity = vector4.X * vector2 + vector4.Y * vector;
		float num4 = 9.7f;
		playerProjectile.m_Acceleration.X = 0f;
		playerProjectile.m_Acceleration.Y = num4 * playerProjectile.m_ProjectileData.m_Mass;
		Vector2 vector5 = targetLocation + num3 * targetVelocity;
		float y2 = ((vector5 - playerProjectile.vLocation).Y - 0.5f * playerProjectile.m_Acceleration.Y * num3 * num3) / num3;
		playerProjectile.m_Velocity.Y = y2;
		playerProjectile.m_ProjectileData.m_LifeTime = num3;
		if (playerProjectile.m_Velocity.X < 0f)
		{
			playerProjectile.m_ProjectileData.m_IsFacingRight = false;
		}
		else
		{
			playerProjectile.m_ProjectileData.m_IsFacingRight = true;
		}
	}
}
