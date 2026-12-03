using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Social.GameFriendViewer.SelectedFriendNames;

namespace TinyNiceVikings.Network.Social.GameFriendViewer;

internal class FriendDisplayEntryBox : GameObject
{
	internal static float NameWidth = 450f;

	internal static float FaceWidth = 200f;

	internal static float PartyWidth = 100f;

	internal static float ClanWidth = 150f;

	internal static float CheckBoxWidth = 150f;

	internal static float HeightOfEntry = 60f;

	public FriendEntryBoxType entryboxtype;

	private Vector2 vScale;

	public FriendEntryBoxContent entrycontent;

	public FriendDisplayEntryBox(FriendEntryBoxType boxtype, int HorizontalIndex, int LateralIndex, bool IsHeading, bool WillHaveCheckBox, bool WillHaveClan, Friend_tlv friend, Player player)
	{
		entryboxtype = boxtype;
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		float num = 1024f - (NameWidth + FaceWidth + PartyWidth);
		if (WillHaveCheckBox)
		{
			num -= CheckBoxWidth;
		}
		num /= 2f;
		vLocation = new Vector2(num + NameWidth * 0.5f, 0f);
		if (HorizontalIndex > 0)
		{
			vLocation.X += NameWidth * 0.5f;
			vLocation.X += FaceWidth * 0.5f;
		}
		if (HorizontalIndex > 1)
		{
			vLocation.X += FaceWidth * 0.5f;
			vLocation.X += PartyWidth * 0.5f;
		}
		if (HorizontalIndex > 2 && WillHaveClan)
		{
			vLocation.X += PartyWidth * 0.5f;
			vLocation.X += ClanWidth * 0.5f;
		}
		if (HorizontalIndex > 2 && !WillHaveClan && WillHaveCheckBox)
		{
			vLocation.X += PartyWidth * 0.5f;
			vLocation.X += CheckBoxWidth * 0.5f;
		}
		if (HorizontalIndex > 3 && WillHaveClan && WillHaveCheckBox)
		{
			vLocation.X += ClanWidth * 0.5f;
			vLocation.X += CheckBoxWidth * 0.5f;
		}
		entrycontent = new FriendEntryBoxContent(IsHeading, boxtype);
		float num2 = 2f;
		switch (entryboxtype)
		{
		case FriendEntryBoxType.Name:
			vScale = new Vector2(NameWidth - num2, HeightOfEntry - num2);
			if (IsHeading)
			{
				entrycontent.Text = Localization.GetText(1243);
			}
			else
			{
				entrycontent.Text = friend.CurrentDisplayName;
			}
			break;
		case FriendEntryBoxType.Face:
			vScale = new Vector2(FaceWidth - num2, HeightOfEntry - num2);
			if (IsHeading)
			{
				entrycontent.Text = Localization.GetText(1709);
			}
			break;
		case FriendEntryBoxType.Party:
		{
			vScale = new Vector2(PartyWidth - num2, HeightOfEntry - num2);
			if (IsHeading)
			{
				entrycontent.Text = Localization.GetText(272);
				break;
			}
			entrycontent.SetToTick(IsTick: false);
			for (int i = 0; i < player.party.partymembers.Count; i++)
			{
				if (player.party.partymembers[i].VikingUID == friend.GetThisUID(SocialType.Vikings_UID, out var _))
				{
					entrycontent.SetToTick(IsTick: true);
				}
			}
			entrycontent.vLocation.X = 0f;
			entrycontent.vLocation.Y += 10f;
			break;
		}
		case FriendEntryBoxType.Clan:
			vScale = new Vector2(ClanWidth - num2, HeightOfEntry - num2);
			if (IsHeading)
			{
				entrycontent.Text = "Clan";
			}
			else
			{
				entrycontent.Text = friend.CurrentDisplayName;
			}
			break;
		case FriendEntryBoxType.CheckBox:
			vScale = new Vector2(CheckBoxWidth - num2, HeightOfEntry - num2);
			if (IsHeading)
			{
				entrycontent.Text = Localization.GetText(1264);
			}
			else
			{
				entrycontent.SetToCheckBox();
			}
			break;
		}
		SetAllColours(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		if (HorizontalIndex % 2 == 0)
		{
			SetAlpha(0.6f);
			if (LateralIndex % 2 == 0)
			{
				SetAlpha(0.3f);
			}
		}
		else
		{
			SetAlpha(0.5f);
			if (LateralIndex % 2 == 0)
			{
				SetAlpha(0.2f);
			}
		}
		if (IsHeading)
		{
			SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		}
	}

	public bool UpdateCheckBox(Vector2 Offset, Player player, float DeltaTime)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && player.player.touchinput.MultiTouchTapArray[0].Y < SelectedFriendNamesManager.CurrentInputMaskHeight)
		{
			result = entrycontent.UpdateFriendEntryCheckBox(DeltaTime, player, vLocation + Offset);
		}
		return result;
	}

	public void DrawFriendDisplayEntryBox(SpriteBatch pointspritebatch, Vector2 Offset, bool IsLocked)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
		entrycontent.DrawFriendEntryBoxContent(pointspritebatch, Offset + vLocation, IsLocked);
	}
}
