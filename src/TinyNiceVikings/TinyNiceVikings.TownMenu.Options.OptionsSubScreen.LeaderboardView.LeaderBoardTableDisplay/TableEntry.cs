using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardTableDisplay;

internal class TableEntry
{
	public EntryBox[] entries;

	private Vector2 VerticalBaseOffset;

	private LerpHandler_Float lerper;

	private float LerpMultiplier;

	private bool IsPlayer;

	public TableEntry(LeaderBoardEntry leaderboardentry, int HeightIndex)
	{
		entries = new EntryBox[4];
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i] = new EntryBox(i, HeightIndex, leaderboardentry);
		}
		SetLerp();
		LerpMultiplier = 1f;
		if (HeightIndex % 2 == 0)
		{
			LerpMultiplier = -1f;
		}
		VerticalBaseOffset.Y = (float)(HeightIndex + 1) * EntryBox.HeightOfEntry;
		VerticalBaseOffset.Y += EntryBox.HeightOfEntry * 0.5f;
	}

	public void SetToPlayer()
	{
		IsPlayer = true;
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i].SetToPlayer();
		}
	}

	public TableEntry(bool ThisIsTheHeading)
	{
		entries = new EntryBox[4];
		LerpMultiplier = 1f;
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i] = new EntryBox(i, 0, null, IsHeading: true);
		}
		VerticalBaseOffset.Y = EntryBox.HeightOfEntry * 0.5f;
		SetLerp();
	}

	private void SetLerp()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 1.5f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 1.5f);
	}

	public void UpdateTableEntry(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i].UpdateEntryBox();
		}
	}

	public void DrawTableEntry(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i].DrawEntryBox(pointspritebatch, VerticalBaseOffset + new Vector2(lerper.Value * LerpMultiplier, 0f));
		}
	}
}
