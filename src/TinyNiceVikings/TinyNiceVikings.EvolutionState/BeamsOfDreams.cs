using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.EvolutionState;

internal class BeamsOfDreams
{
	private List<BeamO> beams;

	public BeamsOfDreams()
	{
		beams = new List<BeamO>();
		for (int i = 0; i < 100; i++)
		{
			BeamO item = new BeamO();
			beams.Add(item);
		}
	}

	public void UpdateBeamsOfDreams(float DeltaTime)
	{
		for (int i = 0; i < beams.Count; i++)
		{
			beams[i].UpdateBeamO(DeltaTime);
		}
	}

	public void DrawBeamsOfDreams(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < beams.Count; i++)
		{
			beams[i].DrawBeam(pointspritebatch);
		}
	}
}
