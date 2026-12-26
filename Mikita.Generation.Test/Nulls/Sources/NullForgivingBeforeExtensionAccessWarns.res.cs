static class Sample
	{
		static int Read(string? value)
			=> value!.LengthPlusOne;
	}

static class TextExtensions
	{
		extension(string value)
			{
				public int LengthPlusOne
					=> value.Length + 1;
			}
	}