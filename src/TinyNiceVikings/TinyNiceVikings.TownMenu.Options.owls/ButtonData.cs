using Microsoft.Xna.Framework;
using Spring.Comms;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.TownMenu.Options.owls;

internal class ButtonData
{
	internal static Vector2 GetOwlTargetLocation(OwlButtonType buttontype)
	{
		Vector2 result = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Options);
		if (buttontype == OwlButtonType.SkipToTownFromValhalla)
		{
			result = Vector2.Zero;
		}
		switch (buttontype)
		{
		case OwlButtonType.Pixona:
			result += new Vector2(-250f, -300f);
			break;
		case OwlButtonType.Facebook:
			result += new Vector2(-50f, -300f);
			break;
		case OwlButtonType.CloudSave:
			result += new Vector2(-40f, -300f);
			break;
		case OwlButtonType.Credits:
			result += new Vector2(-150f, -100f);
			break;
		case OwlButtonType.SoundOptions:
			result += new Vector2(50f, -100f);
			break;
		case OwlButtonType.Support:
			result += new Vector2(-350f, -100f);
			break;
		case OwlButtonType.Leaderboards:
			result += new Vector2(230f, -110f);
			break;
		case OwlButtonType.SkipToTownFromValhalla:
			result += new Vector2(300f, -250f);
			break;
		case OwlButtonType.Achievements:
			result += new Vector2(140f, -320f);
			break;
		}
		return result;
	}

	internal static Rectangle GetButtonRect(OwlButtonType buttontype, ref Vector2 OffsetToBeak, Player player)
	{
		OffsetToBeak = new Vector2(0f, 0f);
		Rectangle result = Game1.WHitePixelRect;
		switch (buttontype)
		{
		case OwlButtonType.Pixona:
		{
			player.socialData.GetThisUID(SocialType.Pixona, out var HasThisID);
			if (HasThisID)
			{
				result = new Rectangle(365, 42, 29, 38);
				OffsetToBeak = new Vector2(15f * SceneData.PixelScale, 0f);
			}
			else
			{
				result = new Rectangle(395, 42, 29, 39);
				OffsetToBeak = new Vector2(15f * SceneData.PixelScale, 0f);
			}
			result = new Rectangle(144, 701, 29, 39);
			break;
		}
		case OwlButtonType.Facebook:
			result = new Rectangle(144, 701, 29, 39);
			OffsetToBeak = new Vector2(15f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.CloudSave:
			result = new Rectangle(377, 82, 39, 44);
			OffsetToBeak = new Vector2(20f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.Credits:
			result = new Rectangle(271, 43, 32, 41);
			OffsetToBeak = new Vector2(16f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.SoundOptions:
			result = new Rectangle(335, 42, 29, 44);
			OffsetToBeak = new Vector2(11f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.Support:
			result = new Rectangle(304, 43, 30, 44);
			OffsetToBeak = new Vector2(11f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.Leaderboards:
			result = new Rectangle(326, 88, 50, 50);
			OffsetToBeak = new Vector2(25f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.SkipToTownFromValhalla:
			result = new Rectangle(626, 237, 50, 49);
			OffsetToBeak = new Vector2(26f * SceneData.PixelScale, 0f);
			break;
		case OwlButtonType.Achievements:
			result = new Rectangle(474, 0, 47, 46);
			OffsetToBeak = new Vector2(24f * SceneData.PixelScale, 0f);
			break;
		}
		return result;
	}
}
