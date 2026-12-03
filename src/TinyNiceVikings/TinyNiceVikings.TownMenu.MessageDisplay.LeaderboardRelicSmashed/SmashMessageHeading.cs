using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;

internal class SmashMessageHeading : GameObject
{
	private float DelayTimer;

	private PopLerper plerper;

	private string Text;

	public SmashMessageHeading(bool WasSmash, string Name, int Index, float StartDelay, Player player, bool IsSubHeading = false, int Wave = 0, bool RetakeMessage = false, int TrophyIndex = -1)
	{
		plerper = new PopLerper();
		scale = 6f;
		vLocation = new Vector2(512f, 150f);
		DelayTimer = StartDelay;
		switch (Index)
		{
		case 0:
			Text = Name;
			break;
		case 1:
			vLocation.Y += 45f;
			break;
		case 2:
			vLocation.Y += 300f;
			break;
		case 3:
			vLocation.Y += 350f;
			break;
		}
		if (WasSmash)
		{
			SetAllColours(ColourData.MainRed);
			if (Index == 1)
			{
				Text = "SMASHED YOUR RELIC!";
			}
			if (!IsSubHeading)
			{
				return;
			}
			if (TrophyIndex < 0)
			{
				scale = 4f;
				Text = "SMASH FAILED! YOU HAVE NO RELICS LEFT!!";
				SetAllColours(ColourData.GoldTextColour);
				if (RetakeMessage)
				{
					Text = " ";
				}
				return;
			}
			scale = 4f;
			Text = WorldLayoutData.GetTownName(Wave);
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave.Count > 1)
			{
				Text = "Wave " + (Wave + 1);
			}
			else
			{
				Text += " Relic has been destroyed";
			}
			if (RetakeMessage)
			{
				if (player.trophy_andworldprogress.trophiesandprogress_FullWave.Count > 1)
				{
					Text = Text + "Relic From Journey " + Wave + " Has Been destroyed";
				}
				else
				{
					Text = "Retake Lost Relics, by replaying those areas";
				}
			}
		}
		else
		{
			switch (Index)
			{
			case 1:
				Text = "SHOWED MERCY!";
				break;
			case 2:
				scale = 4f;
				Text = "This Player chose to not smash";
				break;
			case 3:
				scale = 4f;
				Text = "one of your relics.";
				break;
			}
			SetAllColours(ColourData.GoldTextColour);
		}
	}

	public void UpdateSmashMessageHeading(float DeltaTime)
	{
		if (DelayTimer > 0f)
		{
			DelayTimer -= DeltaTime;
		}
		else
		{
			plerper.OnUpdate(DeltaTime);
		}
	}

	public void DrawSmashMessageHeading(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		if (DelayTimer <= 0f)
		{
			TextFunctions.DrawJustifiedText(Text, scale * plerper.CurrentValue, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
