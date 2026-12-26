using Mikita.Nulls;
using Mikita.Structs.Referring;

static class Sample
	{
		static string Read(IRef<string?> value)
			=> value.NotNull().Value.NotNull();
	}