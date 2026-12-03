using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.RewardsScreen;

internal class EntryHolder
{
	private List<RewardEntry> rewardentrylist;

	public float FullHeight_WithSCreenHeightRemoved;

	private Vector2 DragOffset;

	private GameObject BG;

	public Vector2 BGScale;

	public EntryHolder(Player player, EventReward reward)
	{
		float num = 763f;
		BG = new GameObject();
		BG.DrawRect = Game1.WHitePixelRect;
		BG.SetAllColours(ColourData.GoldTextColour);
		BG.SetAlpha(0.3f);
		BG.DrawOrigin.X = 0.5f;
		BG.vLocation.X = num;
		BGScale = new Vector2(RewardEntry.Width + 20f, 768f);
		rewardentrylist = new List<RewardEntry>();
		for (int i = 0; i < reward.Rankrewards.Count; i++)
		{
			RewardEntry item = new RewardEntry(reward.Rankrewards[i], i, num);
			rewardentrylist.Add(item);
		}
		TokenReward.SortListOfRewardEntries(ref rewardentrylist, reward.Rankrewards);
		if (rewardentrylist.Count > 0)
		{
			FullHeight_WithSCreenHeightRemoved = rewardentrylist[rewardentrylist.Count - 1].Position.Y + rewardentrylist[rewardentrylist.Count - 1].BGScale.Y;
		}
		FullHeight_WithSCreenHeightRemoved -= Sengine.ReferenceScreenRes.Y * Sengine.ScreenRationReductionMultiplier.Y;
		FullHeight_WithSCreenHeightRemoved *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		DragOffset = Vector2.Zero;
	}

	public void UpdateEntryHolder(float DeltaTime, Player player)
	{
		if (FullHeight_WithSCreenHeightRemoved > 0f)
		{
			DragOffset.Y += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.Y, 100f, 0f - FullHeight_WithSCreenHeightRemoved, 0f, DragOffset.Y);
		}
		for (int i = 0; i < rewardentrylist.Count; i++)
		{
			rewardentrylist[i].UpdateRewardEntry(DeltaTime);
		}
	}

	public void DrawEntryHolder(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BG.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, BGScale);
		for (int i = 0; i < rewardentrylist.Count; i++)
		{
			rewardentrylist[i].DrawRewardEntry(pointspritebatch, Offset + DragOffset);
		}
	}
}
