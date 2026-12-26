using Mikita.Nulls;

static class Sample
	{
		static string Read(string? value)
			=> value!;
	}