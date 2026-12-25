using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Literals;

public static class LiteralDiagnostics
	{
		public static readonly DiagnosticDescriptor NonLiteralReceiver
			= Descriptor
				(
					id: "MIK0011",
					title: "Mikita literal requires a numeric literal",
					message: "The '{0}' literal can only be accessed directly on"
						+ " a numeric literal; use '{1}' instead.",
					severity: DiagnosticSeverity.Error
				);

		public static readonly DiagnosticDescriptor StaticFactoryReplacement
			= Descriptor
				(
					id: "MIK0012",
					title: "Mikita static factory can be replaced by a literal",
					message: "'{0}' can be written as '{1}'.",
					severity: DiagnosticSeverity.Warning
				);

		private static DiagnosticDescriptor Descriptor
			(
				string id,
				string title,
				string message,
				DiagnosticSeverity severity
			)
			=> new
				(
					id: id,
					title: title,
					messageFormat: message,
					category: Category,
					defaultSeverity: severity,
					isEnabledByDefault: true
				);

		private const string Category
			= "Mikita.Generation";
	}