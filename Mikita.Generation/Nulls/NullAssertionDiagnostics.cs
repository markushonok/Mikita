using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Nulls;

public static class NullAssertionDiagnostics
	{
		public static readonly DiagnosticDescriptor NullForgivingLeaks
			= Descriptor
				(
					id: "MIK0013",
					title: "Null-forgiving operator may leak null",
					message: "The null-forgiving operator may leak null here;"
						+ " use 'NotNull()' instead."
				);

		public static readonly DiagnosticDescriptor NotNullInsideExpression
			= Descriptor
				(
					id: "MIK0014",
					title: "Null assertion inside an expression is redundant",
					message: "'NotNull()' before a dereference is redundant;"
						+ " use '!' instead."
				);

		private static DiagnosticDescriptor Descriptor
			(
				string id,
				string title,
				string message
			)
			=> new
				(
					id: id,
					title: title,
					messageFormat: message,
					category: Category,
					defaultSeverity: DiagnosticSeverity.Warning,
					isEnabledByDefault: true
				);

		private const string Category
			= "Mikita.Generation";
	}