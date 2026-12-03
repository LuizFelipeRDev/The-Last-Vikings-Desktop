using Microsoft.Xna.Framework.Graphics;
using SEngine.Rendering;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.TreeLine;

internal class TreeLineManager
{
	private ZDepthDrawSorter zdepthdrawsorter;

	private TreeLine treeline;

	private TreeLineType currenttreelinetype;

	public TreeLineManager()
	{
		currenttreelinetype = WorldLayoutData.CurrentlyActive_TreeLinetype;
		treeline = new TreeLine(WorldLayoutData.CurrentlyActive_TreeLinetype);
	}

	public void UpdateTreeLineManager(float DeltaTime)
	{
		if (WorldLayoutData.CurrentlyActive_TreeLinetype != currenttreelinetype)
		{
			treeline.SetNewTreeLineType(WorldLayoutData.CurrentlyActive_TreeLinetype);
			currenttreelinetype = WorldLayoutData.CurrentlyActive_TreeLinetype;
		}
		treeline.UpdateTreeLine(DeltaTime);
	}

	public void DrawTreeLineManager(SpriteBatch pointspritebatch)
	{
		treeline.DrawTreeLine(pointspritebatch);
	}
}
