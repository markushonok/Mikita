using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Texts;

public static class DiagnosticInstancing
	{
		extension(DiagnosticDescriptor descriptor)
			{
				public Diagnostic Create
					(
						Location location,
						string message
					)
					=> Diagnostic.Create
						(
							descriptor.Id,
							descriptor.Category,
							message,
							descriptor.DefaultSeverity,
							descriptor.DefaultSeverity,
							descriptor.IsEnabledByDefault,
							descriptor.DefaultSeverity
								== DiagnosticSeverity.Warning
								? 1
								: 0,
							descriptor.Title,
							descriptor.Description,
							descriptor.HelpLinkUri,
							location
						);
			}
	}