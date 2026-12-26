using Mikita.Nulls;

static class Sample
	{
		static string Read(string? value)
			{
				Consume(value.NotNull());
				return value.NotNull();
			}

		static void Consume(string value) {}
	}