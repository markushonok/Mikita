namespace Sample;

public interface IConverter
	{
		TResult Convert<TResult>(object value)
			where TResult: class;
	}