namespace Sample;

public interface IBase
	{
		int Count { get; }
	}

public interface IDerived: IBase
	{
		void Run();
	}