using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Threading;

namespace Mikita.Generation.Nulls;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullAssertionAnalyzer
	: DiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
			=> ImmutableArray.Create
				(
					NullAssertionDiagnostic.NullForgivingLeaks,
					NullAssertionDiagnostic.NotNullInsideExpression
				);

		public override void Initialize(AnalysisContext context)
			{
				context.ConfigureGeneratedCodeAnalysis
					(
						GeneratedCodeAnalysisFlags.None
					);
				context.EnableConcurrentExecution();
				context.RegisterSyntaxNodeAction
					(
						AnalyzeNullForgiving,
						SyntaxKind.SuppressNullableWarningExpression
					);
				context.RegisterSyntaxNodeAction
					(
						AnalyzeInvocation,
						SyntaxKind.InvocationExpression
					);
			}

		private static void AnalyzeNullForgiving
			(
				SyntaxNodeAnalysisContext context
			)
			{
				var expression
					= (PostfixUnaryExpressionSyntax) context.Node;

				if
					(
						IsDereferenced
							(
								expression,
								context.SemanticModel,
								context.CancellationToken
							)
					)
					return;

				context.ReportDiagnostic
					(
						NullAssertionDiagnostic.NullForgivingLeaks.Create
							(
								expression.GetLocation(),
								NullAssertionDiagnostic
									.NullForgivingLeaksText
							)
					);
			}

		private static void AnalyzeInvocation
			(
				SyntaxNodeAnalysisContext context
			)
			{
				var invocation
					= (InvocationExpressionSyntax) context.Node;

				if (!HasNotNullName(invocation))
					return;

				var method = context.SemanticModel
					.GetSymbolInfo(invocation, context.CancellationToken)
					.Symbol as IMethodSymbol;

				if (!IsNullAssert(method))
					return;

				if
					(
						!IsDereferenced
							(
								invocation,
								context.SemanticModel,
								context.CancellationToken
							)
					)
					return;

				context.ReportDiagnostic
					(
						NullAssertionDiagnostic.NotNullInsideExpression.Create
							(
								invocation.GetLocation(),
								NullAssertionDiagnostic.NotNullInsideExpressionText
							)
					);
			}

		private static bool HasNotNullName
			(
				InvocationExpressionSyntax invocation
			)
			=> invocation.Expression switch
				{
					MemberAccessExpressionSyntax access
						=> access.Name.Identifier.ValueText == "NotNull",
					SimpleNameSyntax name
						=> name.Identifier.ValueText == "NotNull",
					_ => false
				};

		private static bool IsNullAssert(IMethodSymbol? method)
			=> method is not null
				&& method.Name == "NotNull"
				&& method.OriginalDefinition.ContainingType
					?.ToDisplayString() == "Mikita.Nulls.NullAssert";

		private static bool IsDereferenced
			(
				ExpressionSyntax expression,
				SemanticModel model,
				CancellationToken cancel
			)
			{
				var current = OutermostParenthesized(expression);

				return current.Parent switch
					{
						MemberAccessExpressionSyntax access
							when access.Expression == current
							=> !IsInstanceExtension
								(
									model
										.GetSymbolInfo(access, cancel)
										.Symbol
								),
						ElementAccessExpressionSyntax element
							when element.Expression == current
							=> !IsInstanceExtension
								(
									model
										.GetSymbolInfo(element, cancel)
										.Symbol
								),
						InvocationExpressionSyntax invocation
							when invocation.Expression == current
							=> !IsInstanceExtension
								(
									model
										.GetSymbolInfo(invocation, cancel)
										.Symbol
								),
						_ => false
					};
			}

		private static ExpressionSyntax OutermostParenthesized
			(
				ExpressionSyntax expression
			)
			{
				var current = expression;

				while (current.Parent is ParenthesizedExpressionSyntax parenthesized)
					current = parenthesized;

				return current;
			}

		private static bool IsInstanceExtension(ISymbol? symbol)
			=> symbol is { IsStatic: false }
				&& (symbol.ContainingType?.TypeKind == TypeKind.Extension
					|| symbol is IMethodSymbol
						{
							IsExtensionMethod: true
						}
					|| symbol is IMethodSymbol
						{
							ReducedFrom: not null
						});
	}