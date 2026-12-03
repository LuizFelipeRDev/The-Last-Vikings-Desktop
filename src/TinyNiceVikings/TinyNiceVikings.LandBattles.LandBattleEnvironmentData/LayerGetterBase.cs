using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

internal class LayerGetterBase
{
	public virtual Rectangle GetLayerItem(int _landtype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		return new Rectangle(0, 0, 100, 100);
	}

	public virtual void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		GapSet = 0;
	}

	public void SetDrawOrigingVertical(ref Vector2 DrawOrigin, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		if (VerticalOffsetMin == VerticalOffsetMax)
		{
			DrawOrigin.Y += VerticalOffsetMin;
		}
		else
		{
			DrawOrigin.Y += Game1.Rnd.Next(VerticalOffsetMin, VerticalOffsetMax + 1);
		}
	}
}
