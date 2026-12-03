using System;
using Android.Content;

namespace TinyNiceVikings;

internal class ChatReciever : BroadcastReceiver
{
	public override void OnReceive(Context context, Intent intent)
	{
		string stringExtra = intent.GetStringExtra("Msg");
		Console.WriteLine(stringExtra);
	}
}
