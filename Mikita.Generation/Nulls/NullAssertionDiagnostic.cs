using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Nulls;

public static class NullAssertionDiagnostic
	{
		public static readonly DiagnosticDescriptor NullForgivingLeaks
			= Descriptor
				(
					id: "MIK0013",
					key: "mik0013",
					severity: DiagnosticSeverity.Warning
				);

		public static readonly DiagnosticDescriptor NotNullInsideExpression
			= Descriptor
				(
					id: "MIK0014",
					key: "mik0014",
					severity: DiagnosticSeverity.Warning
				);

		private static DiagnosticDescriptor Descriptor
			(
				string id,
				string key,
				DiagnosticSeverity severity
			)
			{
				var title = MessageSource.Instance.TextWith
					(
						MessageFile,
						key + "-title"
					);
				var message = MessageSource.Instance.TextWith
					(
						MessageFile,
						key + "-message"
					);

				return new
					(
						id: id,
						title: title,
						messageFormat: message,
						category: Category,
						defaultSeverity: severity,
						isEnabledByDefault: true
					);
			}

		private const string Category
			= "Mikita.Generation";

		public static string NullForgivingLeaksText
			=> MessageSource.Instance.TextWith
				(
					MessageFile,
					"mik0013-message"
				);

		public static string NotNullInsideExpressionText
			=> MessageSource.Instance.TextWith
				(
					MessageFile,
					"mik0014-message"
				);

		private const string MessageFile
			= "Nulls/Messages.ftl";
	}