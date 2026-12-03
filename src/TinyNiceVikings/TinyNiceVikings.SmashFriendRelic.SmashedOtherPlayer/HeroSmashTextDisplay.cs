using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.SmashFriendRelic.SmashedOtherPlayer;

internal class HeroSmashTextDisplay
{
	private string Heading;

	private GameObject headingobj;

	private string SubHeadingString;

	private string SubHeadingStringName;

	private LerpHandler_Float lerper;

	private GameObject SubHeading;

	private string NextSubHeadingString;

	private string NextSubHeadingStringName;

	private bool readyToSwitchToHeadingTwo;

	public string SmashedRemoteOpponentDisplayName;

	public HeroSmashTextDisplay(Player player, int Index)
	{
		SmashedRemoteOpponentDisplayName = player.livestats.LeaderboardFriendsJustBeaten[Index].PlayerDisplayName;
		readyToSwitchToHeadingTwo = false;
		NextSubHeadingString = " ";
		NextSubHeadingStringName = " ";
		lerper = new LerpHandler_Float();
		Heading = "YOU BEAT A FRIEND!";
		headingobj = new GameObject();
		headingobj.scale = 8f;
		headingobj.SetAllColours(ColourData.GoldTextColour);
		headingobj.vLocation = new Vector2(512f, 100f);
		SetSubString(player, Index);
		SubHeading = new GameObject();
		SubHeading.scale = 5f;
		SubHeading.SetAllColours(ColourData.GoldTextColour);
		SubHeading.vLocation = new Vector2(512f, 160f);
	}

	private void SetSubString(Player player, int Index)
	{
		SubHeadingStringName = player.livestats.LeaderboardFriendsJustBeaten[Index].PlayerDisplayName;
		SubHeadingString = "Will you smash one of their relics?";
		LerpOnSubHeading();
	}

	private void LerpOnSubHeading()
	{
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
	}

	public void DoEvent(bool WasSmash)
	{
		lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
		if (WasSmash)
		{
			NextSubHeadingString = "RELIC SMASHED!";
		}
		else
		{
			NextSubHeadingString = "WAS SHOWN LENIENCY!";
		}
		readyToSwitchToHeadingTwo = true;
	}

	public void UpdateHeroSmashTextDisplay(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		if (readyToSwitchToHeadingTwo && lerper.Value < -1000f)
		{
			SubHeadingString = NextSubHeadingString;
			lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
			readyToSwitchToHeadingTwo = false;
		}
	}

	public void DrawHeroSmashTextDisplay(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Heading, headingobj.scale, headingobj.vLocation, headingobj.GetColour(), headingobj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(SubHeadingStringName, SubHeading.scale, SubHeading.vLocation + new Vector2(lerper.Value, 0f), SubHeading.GetColour(), SubHeading.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(SubHeadingString, SubHeading.scale, SubHeading.vLocation + new Vector2(lerper.Value, 40f), SubHeading.GetColour(), SubHeading.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
