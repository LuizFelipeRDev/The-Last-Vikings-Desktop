namespace TinyNiceVikings.MessageDisplaySystem.MessageButtonHandlers;

internal class SendEmailForConflict
{
	private bool MessageHadBeenGenerated;

	private string MessageBody;

	private int CNTR;

	public bool UpdateSendEmailForConflict(messageDisplayCharacter messagedisplayguy, Player player)
	{
		if (messagedisplayguy.IsComplete && player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			CNTR++;
			if (CNTR > 1)
			{
				for (int num = PendingMessages.pendingmessages.Count - 1; num > -1; num--)
				{
					_ = PendingMessages.pendingmessages;
					if (false)
					{
						PendingMessages.pendingmessages.RemoveAt(num);
					}
					PendingMessages.WaitingToDisplayInstantlyImportantMessage = false;
					PendingMessages.WaitingToDisplayNormalPriorityMessage = false;
				}
				return true;
			}
		}
		return false;
	}

	public void DrawSendEmailForConflict()
	{
	}
}
