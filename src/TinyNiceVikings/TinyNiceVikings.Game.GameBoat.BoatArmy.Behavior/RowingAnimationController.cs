using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;

internal class RowingAnimationController
{
	private int index;

	private int[] animframes;

	private static Vector2[] characterOffsets = new Vector2[20]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 0f),
		new Vector2(1f, 0f),
		new Vector2(1f, 0f),
		new Vector2(2f, 0f),
		new Vector2(2f, 0f),
		new Vector2(3f, 0f),
		new Vector2(3f, 0f),
		new Vector2(4f, 0f),
		new Vector2(4f, 0f),
		new Vector2(5f, 0f),
		new Vector2(5f, 0f),
		new Vector2(4f, 0f),
		new Vector2(4f, 0f),
		new Vector2(2f, -1f),
		new Vector2(2f, -1f),
		new Vector2(0f, -1f),
		new Vector2(0f, -1f),
		new Vector2(-1f, -1f),
		new Vector2(0f, 0f)
	};

	public RowingAnimationController(int rowerindex)
	{
		int num = 20;
		int num2;
		for (num2 = rowerindex * 2; num2 > num; num2 -= num)
		{
		}
		animframes = new int[20]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15, 16, 17, 18, 19
		};
		for (int i = 0; i < num; i++)
		{
			animframes[i] += num2;
			animframes[i] %= num;
		}
	}

	public void SetFrame(int frame)
	{
		index = frame;
	}

	public Vector2 GetAnimationOffset()
	{
		int num = animframes[index];
		return characterOffsets[num];
	}
}
