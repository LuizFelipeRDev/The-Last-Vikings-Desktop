using Microsoft.Xna.Framework;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.HeroSpecials;

internal class HeroSpacial_AttackData
{
	private float SpeedAtMin;

	private float SpeedAtMax;

	public float DamagePerEnemy;

	public float MaxHits;

	public float TimeBetweenHits;

	public float Speed;

	public bool AutoFire;

	public float AutoFireRate;

	public int Ammo;

	public Vector2 FireOrigin;

	public float HoldOnScreenPreChargeTime;

	public float HoldXPos;

	public bool WillOnlyAttackDuringHold;

	public HeroSpacial_AttackData()
	{
		HoldXPos = 100f;
		WillOnlyAttackDuringHold = true;
	}

	public void SetUpForSweep(float _SpeedAtMin, float _SpeedAtMax, bool _AutoFire = false, float _AutoFireRate = 0.3f, int _Ammo = -1, float _HoldOnScreenPreChargeTime = 0f)
	{
		HoldOnScreenPreChargeTime = _HoldOnScreenPreChargeTime;
		SpeedAtMin = _SpeedAtMin;
		SpeedAtMax = _SpeedAtMax;
		AutoFire = _AutoFire;
		AutoFireRate = _AutoFireRate;
		Ammo = _Ammo;
	}

	public void Setup(int PowerLevel)
	{
		Speed = SpeedAtMin + (SpeedAtMax - SpeedAtMin) / (float)HeroData.MaximumHeroLevel_StartsAtZero * (float)PowerLevel;
	}
}
