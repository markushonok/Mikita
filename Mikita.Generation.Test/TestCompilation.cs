using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Mikita.Measurement.Angles;
using System.Collections.Immutable;

namespace Mikita.Generation.Test;

public static class TestCompilation
	{
		public static readonly IFileTextSource Files
			= new FileTextSource(typeof(TestCompilation).Assembly);

		public static ImmutableArray<Diagnostic> Analyze<TAnalyzer>
			(
				string source
			)
			where TAnalyzer: DiagnosticAnalyzer, new()
			{
				var options = new CSharpParseOptions(LanguageVersion.Latest);
				var tree = CSharpSyntaxTree.ParseText
					(
						"#nullable enable\n" + source,
						options
					);

				var compilation = CSharpCompilation.Create
					(
						"TestAssembly",
						[tree],
						References,
						new CSharpCompilationOptions
							(
								OutputKind.DynamicallyLinkedLibrary
							)
					);

				return compilation
					.WithAnalyzers
						(
							ImmutableArray.Create<DiagnosticAnalyzer>
								(
									new TAnalyzer()
								)
						)
					.GetAnalyzerDiagnosticsAsync()
					.GetAwaiter()
					.GetResult();
			}

		private static readonly ImmutableArray<MetadataReference> References
			= BuildReferences();

		private static ImmutableArray<MetadataReference> BuildReferences()
			{
				var references = ImmutableArray.CreateBuilder<MetadataReference>();

				references.AddRange
					(
						((string) AppContext.GetData
							(
								"TRUSTED_PLATFORM_ASSEMBLIES"
							)!
							)
							.Split(Path.PathSeparator)
							.Select
								(
									path => MetadataReference
										.CreateFromFile(path)
								)
					);

				references.Add
					(
						MetadataReference.CreateFromFile
							(
								typeof(Angle<>).Assembly.Location
							)
					);

				return references.ToImmutable();
			}
	}