using System.Collections.Generic;

namespace SEngine.Content;

public class ContentLoadScheduler
{
	public delegate void Del_LoadComplete();

	private static bool IsCurrentlyLoading = false;

	private static List<ContentLoaderEntry> contentstilltoload = new List<ContentLoaderEntry>();

	internal static void LoadContent()
	{
	}

	public static void AddContent(ContentLoaderEntry contentLoaderEntry)
	{
		contentstilltoload.Add(contentLoaderEntry);
		DoLoad();
	}

	internal static void LoadAssetComplete()
	{
		_ = IsCurrentlyLoading;
		IsCurrentlyLoading = false;
		DoLoad();
	}

	internal static void DoLoad()
	{
		if (contentstilltoload.Count > 0 && !IsCurrentlyLoading)
		{
			IsCurrentlyLoading = true;
			ContentLoaderEntry contentLoaderEntry = contentstilltoload[0];
			contentstilltoload.RemoveAt(0);
			contentLoaderEntry.DoLoad(LoadAssetComplete);
		}
	}
}
