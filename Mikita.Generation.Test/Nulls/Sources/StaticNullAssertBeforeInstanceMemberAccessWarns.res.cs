using Mikita.Nulls;

static class Sample
	{
		static int Read(string? value)
			=> NullAssert.NotNull(value).Length;
	}