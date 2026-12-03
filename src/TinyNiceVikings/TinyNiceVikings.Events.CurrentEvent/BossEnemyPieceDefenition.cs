using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks;

namespace TinyNiceVikings.Events.CurrentEvent;

internal class BossEnemyPieceDefenition
{
	public EnemyPieceType piecetype;

	public int Health;

	public bool IsCore;

	public float AttackRateMin;

	public float AttackRateMax;

	public EnemyProjectileType projectiletype;

	public int ProjectleDamage;

	public Vector2 RelativeOrigin;

	public Vector3 BaseColour;

	public Vector3 SecondaryColour;
}
