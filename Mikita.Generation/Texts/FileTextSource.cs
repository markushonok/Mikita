using System.IO;
using System.Reflection;

namespace Mikita.Generation.Texts;

public sealed class FileTextSource
	(
		Assembly assembly
	)
	: IFileTextSource
	{
		public string At(string path)
			{
				using var stream = assembly.GetManifestResourceStream(path)
					?? throw new FileNotFoundException
						(
							$"Text file '{path}' was not found.",
							path
						);
				using var reader = new StreamReader(stream);

				return reader.ReadToEnd();
			}
	}