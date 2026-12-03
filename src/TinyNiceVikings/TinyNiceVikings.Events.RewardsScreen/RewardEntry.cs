using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.RewardsScreen;

internal class RewardEntry
{
	private ItemGFX itemgfx;

	private TieredEntryHeading textstuff;

	public Vector2 Position;

	private GameObject BG;

	public Vector2 BGScale;

	private bool BlockBG;

	private static float HeightOfFullSet = 150f;

	private static float SubtractThis = 50f;

	internal static float Width = 470f;

	public RewardEntry(EventReard_GachaContainer rewardcollection, int Index, float MidPoint, bool IsTeirReard = true)
	{
		BlockBG = false;
		itemgfx = new ItemGFX(rewardcollection.gachapair);
		itemgfx.vLocation = new Vector2(100f, 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		itemgfx.SpinnerIsGo = false;
		itemgfx.TargetScale = 60f / (float)itemgfx.DrawRect.Height * Sengine.ScreenRationReductionMultiplier.Y;
		itemgfx.AutoCompeyePopLerp();
		textstuff = new TieredEntryHeading(rewardcollection, IsTeirReard);
		Position = new Vector2(MidPoint, (float)Index * HeightOfFullSet * Sengine.ScreenRatioUpwardsMultiplier.Y);
		BG = new GameObject();
		BG.DrawRect = Game1.WHitePixelRect;
		BG.DrawOrigin.X = 0.5f;
		BG.vLocation.Y -= 10f;
		BGScale = new Vector2(Width, HeightOfFullSet - 10f);
		BGScale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		BG.SetAlpha(0.6f);
		BG.SetAllColours(0f, 0f, 0f);
		Position.Y += 20f;
	}

	public void Merge(bool IsFirst)
	{
		if (IsFirst)
		{
			BGScale.Y += (HeightOfFullSet - SubtractThis) * Sengine.ScreenRatioUpwardsMultiplier.Y;
			return;
		}
		BlockBG = true;
		textstuff.RemoveHeading();
		Position.Y -= SubtractThis * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void ModifyPos(int NumberOfModsbeforeThis)
	{
		Position.Y -= SubtractThis * (float)NumberOfModsbeforeThis;
	}

	public void UpdateRewardEntry(float DeltaTime)
	{
		itemgfx.updateItemGFX(DeltaTime);
	}

	public void DrawRewardEntry(SpriteBatch pointspritch, Vector2 Offset)
	{
		if (!BlockBG)
		{
			BG.Draw(pointspritch, AssetContainer.SpriteSheet, Position + Offset, BGScale);
		}
		itemgfx.DrawItemGFX(pointspritch, Position + Offset);
		textstuff.DrawTieredEntryHeading(pointspritch, Position + Offset);
	}
}
