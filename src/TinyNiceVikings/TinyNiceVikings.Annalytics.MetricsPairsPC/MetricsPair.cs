namespace TinyNiceVikings.Annalytics.MetricsPairsPC;

internal class MetricsPair
{
	public ValuePairKeyValue ValueUsed;

	public string TableID;

	public float floatValue;

	public int IntegerValue;

	public string StringValue;

	public bool BoolValue;

	public long LongValue;

	public MetricsPair(string _TableID, int IntVal)
	{
		ValueUsed = ValuePairKeyValue.INT;
		TableID = _TableID;
		IntegerValue = IntVal;
	}

	public MetricsPair(string _TableID, float _floatValue)
	{
		ValueUsed = ValuePairKeyValue.FLOAT;
		TableID = _TableID;
		floatValue = _floatValue;
	}

	public MetricsPair(string _TableID, string _StringValue)
	{
		ValueUsed = ValuePairKeyValue.INT;
		TableID = _TableID;
		StringValue = _StringValue;
	}

	public MetricsPair(string _TableID, bool _BoolValue)
	{
		ValueUsed = ValuePairKeyValue.INT;
		TableID = _TableID;
		BoolValue = _BoolValue;
	}

	public MetricsPair(string _TableID, long _LongValue)
	{
		ValueUsed = ValuePairKeyValue.INT;
		TableID = _TableID;
		LongValue = _LongValue;
	}
}
