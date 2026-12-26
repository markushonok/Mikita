using Mikita.Nulls;

static class Sample
	{
		static object? Read(string? value)
			=> (object?) value.NotNull();
	}