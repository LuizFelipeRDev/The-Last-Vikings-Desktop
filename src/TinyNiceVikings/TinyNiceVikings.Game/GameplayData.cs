using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game;

internal class GameplayData
{
	public const float BEAT_TIME = 3f;

	public const int SWIPE_ARROW_COUNT = 12;

	public const float WAVE_SPEED = 2f;

	public static Vector2 ARROW_SCALE = new Vector2(20f, 25f);

	public static Vector2 WAVE_AMPLITUDE = new Vector2(50f, 70f);

	public static Vector2 HUMP_COUNT = new Vector2(1f, 1.5f);

	public const float MAX_BOAT_ACCELERATION = 52.5f;
}
