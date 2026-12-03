using System;
using System.Collections.Generic;

namespace Spring.Comms;

public class EntryHandler
{
	private static EntryHandler EManager;

	private Dictionary<string, Type> InstanceCreators = new Dictionary<string, Type>();

	public static EntryHandler Singleton
	{
		get
		{
			if (EManager == null)
			{
				EManager = new EntryHandler();
			}
			return EManager;
		}
	}

	private EntryHandler()
	{
	}

	public void AddRequestEntry<T>()
	{
		Type typeFromHandle = typeof(T);
		if (!InstanceCreators.ContainsValue(typeFromHandle))
		{
			string key = typeFromHandle.Name.ToString();
			InstanceCreators[key] = typeFromHandle;
		}
	}

	public void AddRequestEntry<T>(string manulName)
	{
		Type typeFromHandle = typeof(T);
		if (!InstanceCreators.ContainsValue(typeFromHandle))
		{
			InstanceCreators[manulName] = typeFromHandle;
		}
	}

	public void AddRequestEntry(DataPacket inObj)
	{
		Type type = inObj.GetType();
		if (!InstanceCreators.ContainsValue(type))
		{
			string key = type.Name.ToString();
			InstanceCreators[key] = type;
		}
	}

	public string SerializeJSON(DataPacket inHandler)
	{
		return inHandler.SerializeJSON();
	}

	public T DeserializeJSON<T>(string inJSON)
	{
		DataPacket dataPacket = (DataPacket)Activator.CreateInstance(typeof(T));
		dataPacket.DeserializeJSON(inJSON);
		return default(T);
	}
}
