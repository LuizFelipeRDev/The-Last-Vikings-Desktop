using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileData
{
	public Weapon m_WeaponType;

	public float m_Mass;

	public float m_RotationSpeed;

	public float m_MinSpeed;

	public float m_MaxSpeed;

	public float m_TimeToHit;

	public bool m_AttachToBoat;

	public bool m_IsFacingRight = true;

	public int m_TargetIndex = -1;

	public int m_TargetSubIndex = -1;

	public float m_LifeTime = 0f;
}
