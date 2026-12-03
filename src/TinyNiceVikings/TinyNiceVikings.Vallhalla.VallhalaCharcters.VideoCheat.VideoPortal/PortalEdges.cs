using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat.VideoPortal;

internal class PortalEdges
{
	private List<PortalEdge> portaledges;

	public PortalEdges(float ParentScale)
	{
		portaledges = new List<PortalEdge>();
		for (int i = 0; i < 4; i++)
		{
			PortalEdge item = new PortalEdge(i, ParentScale);
			portaledges.Add(item);
		}
	}

	public void UpdatePortalEdges(float DeltaTime, Vector2 EntireThingWidth)
	{
		for (int i = 0; i < portaledges.Count; i++)
		{
			portaledges[i].UpdatePortalEdge(DeltaTime, EntireThingWidth);
		}
	}

	public void DrawPortalEdges(SpriteBatch pointspritebatch, Vector2 Position, Vector2 EntireWidth)
	{
		for (int i = 0; i < portaledges.Count; i++)
		{
			portaledges[i].DrawPortalEdge(pointspritebatch, Position, EntireWidth);
		}
	}
}
