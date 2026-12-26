using Mikita.Nulls;

static class Sample
	{
		static int Read(string? value)
			=> value.NotNull().LengthPlusOne;
	}

static class TextExtensions
	{
		extension(string value)
			{
				public int LengthPlusOne
					=> value.Length + 1;
			}
	}