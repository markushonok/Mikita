using Mikita.Generation.Texts;

namespace Mikita.Generation.Test;

public static class FileTextSourceTest
	{
		[Fact]
		public static void ReadsEmbeddedText()
			{
				var files = new FileTextSource
					(
						typeof(FileTextSource).Assembly
					);

				files.At("Literals/Messages.ftl")
					.ShouldContain("mik0011-title");
			}

		[Fact]
		public static void MissingFileFails()
			{
				var files = new FileTextSource
					(
						typeof(FileTextSource).Assembly
					);

				Should.Throw<FileNotFoundException>
					(
						() => files.At("Literals/NoSuch.ftl")
					);
			}
	}