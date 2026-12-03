using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialQueue;

internal class QueuPositionContainer
{
	private List<UniluminatedQueueFrame> frames;

	private Vector2 BasePosition;

	public QueuPositionContainer()
	{
		frames = new List<UniluminatedQueueFrame>();
		for (int i = 0; i < SpecialAttackManager.MaximumQueuLength; i++)
		{
			UniluminatedQueueFrame item = new UniluminatedQueueFrame(i);
			frames.Add(item);
		}
		BasePosition = new Vector2(460f, 620f);
	}

	public Vector2 GetPositin(int ItemIndex)
	{
		return frames[ItemIndex].vLocation + BasePosition;
	}

	public void DrawQueuPositionContainer(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < frames.Count; i++)
		{
			frames[i].DrawUniluminatedQueueFrame(pointspritebatch, BasePosition + Offset);
		}
	}
}
