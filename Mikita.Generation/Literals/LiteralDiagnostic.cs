using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Literals;

public static class LiteralDiagnostic
	{
		public static readonly DiagnosticDescriptor NonLiteralReceiver
			= Descriptor
				(
					id: "MIK0011",
					key: "mik0011",
					severity: DiagnosticSeverity.Error
				);

		public static readonly DiagnosticDescriptor StaticFactoryReplacement
			= Descriptor
				(
					id: "MIK0012",
					key: "mik0012",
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

		public static string NonLiteralReceiverText
			(
				string literal,
				string factory
			)
			=> MessageSource.Instance
				.TextWith(MessageFile, "mik0011-message")
				.Replace("{literal}", literal)
				.Replace("{factory}", factory);

		public static string StaticFactoryReplacementText
			(
				string invocation,
				string literal
			)
			=> MessageSource.Instance
				.TextWith(MessageFile, "mik0012-message")
				.Replace("{invocation}", invocation)
				.Replace("{literal}", literal);

		private const string MessageFile
			= "Literals/Messages.ftl";
	}