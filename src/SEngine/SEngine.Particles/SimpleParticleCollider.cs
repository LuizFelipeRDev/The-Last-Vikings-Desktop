using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SEngine.Particles;

public class SimpleParticleCollider
{
	public float BaseWorldHeight;

	private List<Vector3> LeftRightAndHeight;

	public SimpleParticleCollider(float _BaseWorldHeight)
	{
		BaseWorldHeight = _BaseWorldHeight;
		LeftRightAndHeight = new List<Vector3>();
	}

	public void AddCollider(Vector3 _NewCollider)
	{
		LeftRightAndHeight.Add(_NewCollider);
	}

	public float GetFloorNow(float XLoc)
	{
		for (int i = 0; i < LeftRightAndHeight.Count; i++)
		{
			if (XLoc >= LeftRightAndHeight[i].X && XLoc <= LeftRightAndHeight[i].Y)
			{
				return LeftRightAndHeight[i].Z;
			}
		}
		return BaseWorldHeight;
	}
}
