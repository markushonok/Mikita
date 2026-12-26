using System;
using System.Collections.Generic;
using System.Reflection;

namespace Mikita.Generation.Texts;

public sealed class MessageSource
	(
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>
			catalogs
	)
	: IMessageSource
	{
		public static readonly IMessageSource Instance
			= From(typeof(MessageSource).Assembly);

		public static IMessageSource From(Assembly assembly)
			{
				var paths = new List<string>();

				foreach (var name in assembly.GetManifestResourceNames())
					if (name.EndsWith(".ftl", StringComparison.Ordinal))
						paths.Add(name);

				paths.Sort(StringComparer.Ordinal);

				return From(new FileTextSource(assembly), paths.ToArray());
			}

		public static IMessageSource From
			(
				IFileTextSource files,
				params string[] paths
			)
			{
				var catalogs
					= new Dictionary
						<
							string,
							IReadOnlyDictionary<string, string>
						>
						(
							StringComparer.Ordinal
						);

				foreach (var path in paths)
					catalogs.Add(path, Parse(path, files.At(path)));

				return new MessageSource(catalogs);
			}

		private static IReadOnlyDictionary<string, string> Parse
			(
				string source,
				string text
			)
			{
				var templates = new Dictionary<string, string>
					(
						StringComparer.Ordinal
					);
				var lines = text.Split('\n');

				for (var index = 0; index < lines.Length; index++)
					{
						var line = lines[index].TrimEnd('\r').Trim();

						if (line.Length == 0 || line[0] == '#')
							continue;

						var separator = line.IndexOf('=');

						if (separator < 0)
							throw Invalid(source, index + 1, "missing '='");

						var key = line.Substring(0, separator).Trim();
						var value = line.Substring(separator + 1).Trim();

						if (key.Length == 0 || value.Length == 0)
							throw Invalid
								(
									source,
									index + 1,
									"empty key or value"
								);

						if (templates.ContainsKey(key))
							throw Invalid
								(
									source,
									index + 1,
									$"duplicate key '{key}'"
								);

						templates.Add(key, value);
					}

				return templates;
			}

		private static FormatException Invalid
			(
				string source,
				int line,
				string reason
			)
			=> new
				(
					$"Invalid message source '{source}' at line {line}:"
					+ $" {reason}."
				);

		public string TextWith
			(
				string path,
				string key
			)
			{
				if (!catalogs.TryGetValue(path, out var templates))
					throw new KeyNotFoundException
						(
							$"Message source '{path}' was not found."
						);

				if (templates.TryGetValue(key, out var template))
					return template;

				throw new KeyNotFoundException
					(
						$"Text key '{key}' was not found in '{path}'."
					);
			}
	}