using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackFullscreenBlackOut;

internal class SuperScroller
{
	private List<SuperScrollerPiece> scrollers;

	public SuperScroller()
	{
		scrollers = new List<SuperScrollerPiece>();
		for (int i = 0; i < 20; i++)
		{
			SuperScrollerPiece item = new SuperScrollerPiece(1f);
			scrollers.Add(item);
		}
		for (int j = 0; j < 13; j++)
		{
			SuperScrollerPiece item = new SuperScrollerPiece(2f);
			scrollers.Add(item);
		}
		for (int k = 0; k < 6; k++)
		{
			SuperScrollerPiece item = new SuperScrollerPiece(3f);
			scrollers.Add(item);
		}
		for (int l = 0; l < 3; l++)
		{
			SuperScrollerPiece item = new SuperScrollerPiece(4f);
			scrollers.Add(item);
		}
	}

	public void Activate(Vector3 TgtColour, Vector3 FrontLineColour)
	{
		bool instantClr = false;
		if (scrollers[0].fAlpha == 0f)
		{
			instantClr = true;
		}
		for (int i = 0; i < scrollers.Count; i++)
		{
			scrollers[i].Activate(instantClr, TgtColour, FrontLineColour);
		}
	}

	public void Deactivate()
	{
		for (int i = 0; i < scrollers.Count; i++)
		{
			scrollers[i].Deacivate();
		}
	}

	public void UpdateSuperScroller(float DeltaTime)
	{
		for (int i = 0; i < scrollers.Count; i++)
		{
			scrollers[i].UpdateSuperScrollerPiece(DeltaTime);
		}
	}

	public void DrawSuperScroller(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < scrollers.Count; i++)
		{
			scrollers[i].DrawvSuperScrollerPiece(pointspritebatch);
		}
	}
}
