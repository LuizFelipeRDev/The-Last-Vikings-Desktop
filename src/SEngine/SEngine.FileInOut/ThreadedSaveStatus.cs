namespace SEngine.FileInOut;

public class ThreadedSaveStatus
{
	private static bool IsUsingThreadingForSave;

	private static ThreadedWriteState threadedwritestate = ThreadedWriteState.Count;

	public static bool AutoSimForPC = false;

	public static string LastLoadedString;

	public static ThreadedWriteState threadedWriteState
	{
		get
		{
			return threadedwritestate;
		}
		set
		{
			Logger.Print("threadedWriteState set to " + value);
			threadedwritestate = value;
			if (AutoSimForPC)
			{
				if (threadedwritestate == ThreadedWriteState.Reading)
				{
					threadedwritestate = ThreadedWriteState.ReadSuccess;
				}
				if (threadedwritestate == ThreadedWriteState.Writing)
				{
					threadedwritestate = ThreadedWriteState.WriteSuccess;
				}
			}
		}
	}

	public static void SetToThreadedSaving(bool UseThreading)
	{
		IsUsingThreadingForSave = UseThreading;
	}

	public static bool GetIsThreadedSave()
	{
		return IsUsingThreadingForSave;
	}
}
