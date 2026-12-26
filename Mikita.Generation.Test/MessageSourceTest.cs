using Mikita.Generation.Texts;

namespace Mikita.Generation.Test;

public static class MessageSourceTest
	{
		[Fact]
		public static void InstanceReadsCatalogsByPathAndKey()
			{
				var source = MessageSource.Instance;

				foreach (var (path, key) in new[]
					{
						("Literals/Messages.ftl", "mik0011-title"),
						("Literals/Messages.ftl", "mik0012-message"),
						("Nulls/Messages.ftl", "mik0013-title"),
						("Nulls/Messages.ftl", "mik0014-message")
					})
					source.TextWith(path, key)
						.ShouldNotBeNullOrWhiteSpace();
			}

		[Fact]
		public static void MissingPathFails()
			{
				var source = MessageSource.Instance;

				Should.Throw<KeyNotFoundException>
					(
						() => source.TextWith("NoSuch/Messages.ftl", "key")
					);
			}
	}