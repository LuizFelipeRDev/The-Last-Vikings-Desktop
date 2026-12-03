using System;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class VikingFacebookWallPoster
{
	private static VikingFacebookWallPoster self;

	private VikingFacebookStaticWallPostKind mostRecentPostKind;

	internal static VikingFacebookWallPoster GetInstance()
	{
		if (self == null)
		{
			self = new VikingFacebookWallPoster();
		}
		return self;
	}

	internal VikingFacebookWallPoster()
	{
	}

	internal void PostToWall(VikingFacebookStaticWallPostKind _kind)
	{
		mostRecentPostKind = _kind;
		if (_kind == VikingFacebookStaticWallPostKind.PROMOTE)
		{
		}
	}

	private void OnShareComplete()
	{
		Console.WriteLine("done sharing on facebook wall, kind: " + mostRecentPostKind);
	}
}
