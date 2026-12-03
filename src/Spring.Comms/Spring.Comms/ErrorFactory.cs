using System.Collections.Generic;

namespace Spring.Comms;

public class ErrorFactory
{
	private static ErrorFactory TheFactory;

	public Dictionary<object, ErrorDataPacket> ObjectErrorMap = new Dictionary<object, ErrorDataPacket>();

	public static ErrorFactory Singleton
	{
		get
		{
			if (TheFactory == null)
			{
				TheFactory = new ErrorFactory();
			}
			return TheFactory;
		}
	}

	public void AddError(object inObject, string MessageHead, string MessageBody)
	{
		if (!ObjectErrorMap.ContainsKey(inObject))
		{
			ObjectErrorMap[inObject] = new ErrorDataPacket();
		}
		ObjectErrorMap[inObject].MsgHeadStacks.Add(MessageHead);
		ObjectErrorMap[inObject].MsgBodyStacks.Add(MessageBody);
	}

	public void AddError(object inObject, object mergingObject)
	{
		if (ObjectErrorMap.ContainsKey(inObject) && ObjectErrorMap.ContainsKey(mergingObject))
		{
			ObjectErrorMap[inObject].MsgHeadStacks.AddRange(ObjectErrorMap[mergingObject].MsgHeadStacks);
			ObjectErrorMap[inObject].MsgBodyStacks.AddRange(ObjectErrorMap[mergingObject].MsgBodyStacks);
		}
	}

	public void SetErrorPayload(object inObject, byte Payload)
	{
		if (!ObjectErrorMap.ContainsKey(inObject))
		{
			ObjectErrorMap[inObject] = new ErrorDataPacket();
		}
		ObjectErrorMap[inObject].ErrorPayload = Payload;
	}

	public string FinalizeErrorOut(object inObject, bool clearObj = true)
	{
		if (!ObjectErrorMap.ContainsKey(inObject))
		{
			return "";
		}
		ErrorDataPacket inHandler = ObjectErrorMap[inObject];
		if (clearObj)
		{
			ObjectErrorMap.Remove(inObject);
		}
		else
		{
			ObjectErrorMap[inObject].MsgHeadStacks.Clear();
			ObjectErrorMap[inObject].MsgBodyStacks.Clear();
		}
		return EntryHandler.Singleton.SerializeJSON(inHandler);
	}

	private ErrorFactory()
	{
	}
}
