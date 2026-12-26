namespace Sample;

public interface ICounter
	{
		int Value { get; set; }

		string Describe(string suffix);
	}