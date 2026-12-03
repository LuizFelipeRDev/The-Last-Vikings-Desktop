using System.Threading;

namespace SEngine.FileInOut.SaveLoad.Switch;

public class SwitchSaveV2
{
	private enum SaveStatus
	{
		DoSaveNow,
		CurrentlySaving,
		JustCompletedSave,
		None
	}

	public delegate void OnAsyncSaveComplete_Writer(bool Success);

	private static int saveDataSize = 1015808;

	private const int loadBufferSize = 1015808;

	private static bool init = false;

	private Thread thread;

	private bool isThreadRunning;

	private byte[] saveData;

	private OnAsyncSaveComplete_Writer onasyncsavecomplete_writer;

	private SaveStatus currentSaveStatus = SaveStatus.None;

	public static bool callSwitchExit = false;

	private static SwitchSaveV2 singleton;

	public static SwitchSaveV2 Singleton
	{
		get
		{
			if (singleton == null)
			{
				singleton = new SwitchSaveV2();
			}
			return singleton;
		}
	}

	public static void OverrideDefaultSwitchSaveDataHeapSize(int _savedataSize = 1045504)
	{
		saveDataSize = _savedataSize;
	}
}
