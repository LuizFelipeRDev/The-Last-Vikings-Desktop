using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class ResourceEntry
{
	private GameObject Thing;

	private GameObject Text;

	private string TextToWrite;

	private LerpHandler_Float lerper;

	public LootType loottype;

	public ResourceEntry(LootType leettype, string _Text, int Index)
	{
		loottype = leettype;
		Thing = new GameObject();
		Thing.scale = 3f;
		Thing.DrawRect = LootTypes.GetLootTypeToRectangle(leettype);
		Thing.SetDrawOriginToCentre();
		Thing.vLocation.X = 200f;
		Thing.vLocation.Y = 100 + Index * 150;
		TextToWrite = _Text.ToUpper();
		Text = new GameObject();
		Text.SetAllColours(ColourData.GoldTextColour);
		Text.scale = 3f;
		Text.vLocation.X = 300f;
		lerper = new LerpHandler_Float();
		lerper.SetDelay((float)Index * 0.1f);
		lerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1f, 3f, ForceResetSpeed: true);
	}

	public void UpdateResourceEntry(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
	}

	/// <summary>
	/// Resource picker on the ghost ship: the row only reacts once it has
	/// finished sliding in, and only for a clean tap (the desktop port feeds
	/// the mouse, Space and controller clicks through the release tap array).
	/// </summary>
	public bool IsClicked(Player player)
	{
		if (lerper.Value != 0f)
		{
			return false;
		}
		if (player.player.touchinput.ReleaseTapArray[0].X <= 0f)
		{
			return false;
		}
		if (player.player.touchinput.DragActive && player.player.touchinput.DragVector.Length() > 50f)
		{
			return false;
		}
		return MathStuff.CheckPointCollision(CollisionFromCentre: true, new Vector2(512f, Thing.vLocation.Y), 1f, 900f, 110f, player.player.touchinput.ReleaseTapArray[0]);
	}

	public void DrawResourceEntry()
	{
		Vector2 vector = new Vector2(lerper.Value * 1024f, 0f);
		Thing.Draw(AssetContainer.pointspritebatch, AssetContainer.UISheet, vector);
		TextFunctions.DrawJustifiedText(TextToWrite, Text.scale, new Vector2(512f, Thing.vLocation.Y) + vector, Text.GetColour(), Text.fAlpha, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch);
	}
}
