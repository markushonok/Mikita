using Mikita.Nulls;

static class Sample
	{
		static int Read(string? value)
			=> value.NotNull().Length;
	}