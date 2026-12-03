using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MessageDisplay.PVP_RemoteGame;

internal class LootTextManager : GameObject
{
	private string TopText;

	private string TextTwo;

	private bool UseTextThree;

	private string TextThree;

	private NumberLerp numberlerp;

	private float TimerBeforeLerpStart;

	private string ThirdString;

	public bool IsDone;

	private bool ForceDone;

	public LootTextManager(LootType loottype, int LootCountTaken, int NewCount, int OldCount, string opponentName, string AllyName, bool IsNemesisLoss)
	{
		ForceDone = false;
		IsDone = false;
		if (!string.IsNullOrEmpty(AllyName) && !IsNemesisLoss)
		{
			TopText = opponentName + " with " + AllyName + " As An Ally";
		}
		else
		{
			TopText = opponentName;
			if (string.IsNullOrEmpty(TopText))
			{
				TopText = "Not Signed in";
			}
		}
		UseTextThree = false;
		if (IsNemesisLoss)
		{
			TextTwo = "Lost " + LootCountTaken + " " + LootTypes.GetLootTypeToString(loottype) + " To you as your nemesis";
			TextThree = "When they tried to raid your village!";
			UseTextThree = true;
		}
		else
		{
			TextTwo = "Took " + LootCountTaken + " " + LootTypes.GetLootTypeToString(loottype) + " In A Raid Against You";
		}
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextScaleFour;
		vLocation = new Vector2(512f, 150f);
		numberlerp = new NumberLerp();
		numberlerp.SetBasicNumberAndTarget(OldCount, 1f);
		numberlerp.SetNewValue(NewCount);
		ThirdString = LootTypes.GetLootTypeToString(loottype) + " Remaining: ";
		TimerBeforeLerpStart = 0.7f;
	}

	public bool UpdateLootTextManager(float DeltaTime, Player player)
	{
		if (TimerBeforeLerpStart > 0f)
		{
			TimerBeforeLerpStart -= DeltaTime;
		}
		else
		{
			numberlerp.UpdateNumberLerp(DeltaTime);
		}
		if (numberlerp.CurrentTransitioningValue == (float)numberlerp.CurrentTargetValue_DoNotDraw)
		{
			IsDone = true;
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			if (!IsDone)
			{
				numberlerp.CurrentTransitioningValue = numberlerp.CurrentTargetValue_DoNotDraw;
				IsDone = true;
				ForceDone = true;
			}
			else
			{
				ForceDone = true;
			}
		}
		return ForceDone;
	}

	public void DrawLootTextManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(TopText, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(TextTwo, scale, vLocation + Offset + new Vector2(0f, 30f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
		if (UseTextThree)
		{
			TextFunctions.DrawJustifiedText(TextThree, scale, vLocation + Offset + new Vector2(0f, 60f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
		TextFunctions.DrawJustifiedText(ThirdString + (int)numberlerp.CurrentTransitioningValue, scale, vLocation + new Vector2(0f, 350f) + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
