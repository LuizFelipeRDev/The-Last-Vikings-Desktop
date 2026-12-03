using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.Network.Social.GameFriendViewer;

internal class FriendEntryBoxContent : GameObject
{
	private bool DrawImage;

	public string Text;

	private float TextScaleModifier;

	private bool TotalSkip;

	public CheckBox checkbox;

	private bool UsingCheckBox;

	public FriendEntryBoxContent(bool IsHeading, FriendEntryBoxType friendentryboxtype)
	{
		TextScaleModifier = 1f;
		scale = AssetContainer.TextScaleFour;
		if (friendentryboxtype == FriendEntryBoxType.Face)
		{
			DrawRect = new Rectangle(377, 127, 17, 17);
			SetDrawOriginToCentre();
			DrawImage = true;
			scale = 2f;
		}
		if (!DrawImage)
		{
			switch (friendentryboxtype)
			{
			case FriendEntryBoxType.Name:
				vLocation.X -= FriendDisplayEntryBox.NameWidth * 0.5f;
				break;
			case FriendEntryBoxType.Face:
				vLocation.X -= FriendDisplayEntryBox.FaceWidth * 0.5f;
				break;
			case FriendEntryBoxType.Clan:
				vLocation.X -= FriendDisplayEntryBox.ClanWidth * 0.5f;
				break;
			case FriendEntryBoxType.Party:
				vLocation.X -= FriendDisplayEntryBox.PartyWidth * 0.5f;
				break;
			case FriendEntryBoxType.CheckBox:
				vLocation.X -= FriendDisplayEntryBox.CheckBoxWidth * 0.5f;
				break;
			}
			vLocation.X += 10f;
		}
		if (!DrawImage)
		{
			vLocation.Y -= 3.5f * scale;
		}
	}

	public void SetToCheckBox()
	{
		checkbox = new CheckBox();
		UsingCheckBox = true;
	}

	public void SetToTick(bool IsTick)
	{
		if (!IsTick)
		{
			TotalSkip = true;
			return;
		}
		TotalSkip = false;
		DrawImage = true;
		DrawRect = staticContainer.BlueTickRect;
		scale = 3f;
		SetDrawOriginToCentre();
	}

	public bool UpdateFriendEntryCheckBox(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		if (UsingCheckBox && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset, 1f, 100f, FriendDisplayEntryBox.HeightOfEntry, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawFriendEntryBoxContent(SpriteBatch pointspritebatch, Vector2 Position, bool IsLocked)
	{
		if (TotalSkip)
		{
			return;
		}
		if (UsingCheckBox)
		{
			if (!IsLocked)
			{
				checkbox.DrawCheckBox(pointspritebatch, Position);
			}
			return;
		}
		if (DrawImage)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Position);
			return;
		}
		float num = 1f;
		if (IsLocked)
		{
			num = 0.3f;
		}
		TextFunctions.DrawTextWithDropShadow(Text, scale * TextScaleModifier, vLocation + Position, GetColour(), fAlpha * num, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
