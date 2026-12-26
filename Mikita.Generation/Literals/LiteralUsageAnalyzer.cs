using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Linq;

namespace Mikita.Generation.Literals;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LiteralUsageAnalyzer
	: DiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
			=> ImmutableArray.Create
				(
					LiteralDiagnostic.NonLiteralReceiver,
					LiteralDiagnostic.StaticFactoryReplacement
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
						AnalyzeMemberAccess,
						SyntaxKind.SimpleMemberAccessExpression
					);
				context.RegisterSyntaxNodeAction
					(
						AnalyzeMemberBinding,
						SyntaxKind.MemberBindingExpression
					);
			}

		private static void AnalyzeMemberAccess
			(
				SyntaxNodeAnalysisContext context
			)
			{
				var access
					= (MemberAccessExpressionSyntax) context.Node;
				var name = access.Name.Identifier.ValueText;

				if (!HasMember(name))
					return;

				var symbol = context.SemanticModel
					.GetSymbolInfo(access, context.CancellationToken)
					.Symbol;

				if (symbol is null)
					return;

				var form = FormOf(symbol);

				if (form is null)
					return;

				if
					(
						symbol is IPropertySymbol
							&& !IsNumericLiteral(access.Expression)
					)
					{
						ReportNonLiteralReceiver
							(
								context,
								access.GetLocation(),
								form
							);
						return;
					}

				if
					(
						symbol is not IMethodSymbol
							|| access.Parent is not InvocationExpressionSyntax invocation
							|| invocation.Expression != access
					)
					return;

				var number = NumericLiteralOf(invocation);

				if (number is null)
					return;

				var literal = LiteralText
					(
						number,
						form.LiteralSuffix
					);

				context.ReportDiagnostic
					(
						LiteralDiagnostic.StaticFactoryReplacement.Create
							(
								invocation.GetLocation(),
								LiteralDiagnostic.StaticFactoryReplacementText
									(
										invocation.ToString(),
										literal
									)
							)
					);
			}

		private static void AnalyzeMemberBinding
			(
				SyntaxNodeAnalysisContext context
			)
			{
				var binding
					= (MemberBindingExpressionSyntax) context.Node;

				if (!HasMember(binding.Name.Identifier.ValueText))
					return;

				var symbol = context.SemanticModel
					.GetSymbolInfo(binding, context.CancellationToken)
					.Symbol;

				if (symbol is not IPropertySymbol)
					return;

				var form = FormOf(symbol);

				if (form is null)
					return;

				if
					(
						binding.Parent is not ConditionalAccessExpressionSyntax conditional
							|| IsNumericLiteral(conditional.Expression)
					)
					return;

				ReportNonLiteralReceiver(context, binding.GetLocation(), form);
			}

		private static void ReportNonLiteralReceiver
			(
				SyntaxNodeAnalysisContext context,
				Location location,
				LiteralForm form
			)
			=> context.ReportDiagnostic
				(
					LiteralDiagnostic.NonLiteralReceiver.Create
						(
							location,
							LiteralDiagnostic.NonLiteralReceiverText
								(
									form.LiteralSuffix,
									form.FactoryExpression
								)
						)
				);

		private static bool HasMember(string name)
			=> Forms.Any(form => form.HasMember(name));

		private static LiteralForm? FormOf(ISymbol symbol)
			=> Forms.FirstOrDefault(form => form.Matches(symbol));

		private static ExpressionSyntax? NumericLiteralOf
			(
				InvocationExpressionSyntax invocation
			)
			{
				var arguments = invocation.ArgumentList.Arguments;

				if (arguments.Count != 1)
					return null;

				var expression = arguments[0].Expression;

				return IsNumericLiteral(expression) ? expression : null;
			}

		private static bool IsNumericLiteral(ExpressionSyntax expression)
			=> expression switch
				{
					LiteralExpressionSyntax literal
						=> literal.IsKind
							(
								SyntaxKind.NumericLiteralExpression
							),
					ParenthesizedExpressionSyntax parenthesized
						=> IsNumericLiteral(parenthesized.Expression),
					PrefixUnaryExpressionSyntax unary
						when unary.IsKind(SyntaxKind.UnaryMinusExpression)
							|| unary.IsKind(SyntaxKind.UnaryPlusExpression)
						=> IsNumericLiteral(unary.Operand),
					_ => false
				};

		private static string LiteralText
			(
				ExpressionSyntax number,
				string suffix
			)
			{
				var receiver = number switch
					{
						LiteralExpressionSyntax literal
							when literal.IsKind
								(
									SyntaxKind.NumericLiteralExpression
								)
							=> number.ToString(),
						ParenthesizedExpressionSyntax => number.ToString(),
						_ => "(" + number + ")"
					};

				return receiver + "." + suffix;
			}

		private static readonly LiteralForm[] Forms
			=
			[
				new
					(
						"Mikita.Measurement.Angles.AngleLiteral",
						"rad",
						"Mikita.Measurement.Angles.AngleInstancing",
						"FromRadians",
						"Angle.FromRadians"
					),
				new
					(
						"Mikita.Measurement.Angles.AngleLiteral",
						"deg",
						"Mikita.Measurement.Angles.AngleInstancing",
						"FromDegrees",
						"Angle.FromDegrees"
					),
				new
					(
						"Mikita.Measurement.Angles.AngleLiteral",
						"turns",
						"Mikita.Measurement.Angles.AngleInstancing",
						"FromTurns",
						"Angle.FromTurns"
					),
				new
					(
						"Mikita.Measurement.Lengths.LengthLiteral",
						"km",
						"Mikita.Measurement.Lengths.LengthInstancing",
						"FromKilometers",
						"Length.FromKilometers"
					),
				new
					(
						"Mikita.Measurement.Lengths.LengthLiteral",
						"m",
						"Mikita.Measurement.Lengths.LengthInstancing",
						"FromMeters",
						"Length.FromMeters"
					),
				new
					(
						"Mikita.Measurement.Lengths.LengthLiteral",
						"cm",
						"Mikita.Measurement.Lengths.LengthInstancing",
						"FromCentimeters",
						"Length.FromCentimeters"
					),
				new
					(
						"Mikita.Measurement.Lengths.LengthLiteral",
						"mm",
						"Mikita.Measurement.Lengths.LengthInstancing",
						"FromMillimeters",
						"Length.FromMillimeters"
					),
				new
					(
						"Mikita.Measurement.Masses.MassLiterals",
						"t",
						"Mikita.Measurement.Masses.MassInstancing",
						"FromTonnes",
						"Mass.FromTonnes"
					),
				new
					(
						"Mikita.Measurement.Masses.MassLiterals",
						"kg",
						"Mikita.Measurement.Masses.MassInstancing",
						"FromKilograms",
						"Mass.FromKilograms"
					),
				new
					(
						"Mikita.Measurement.Masses.MassLiterals",
						"g",
						"Mikita.Measurement.Masses.MassInstancing",
						"FromGrams",
						"Mass.FromGrams"
					),
				new
					(
						"Mikita.Measurement.Temperatures.TemperatureLiteral",
						"K",
						"Mikita.Measurement.Temperatures.TemperatureInstancing",
						"FromKelvins",
						"Temperature.FromKelvins"
					),
				new
					(
						"Mikita.Measurement.Temperatures.TemperatureLiteral",
						"C",
						"Mikita.Measurement.Temperatures.TemperatureInstancing",
						"FromCelsius",
						"Temperature.FromCelsius"
					),
				new
					(
						"Mikita.Measurement.Temperatures.TemperatureLiteral",
						"F",
						"Mikita.Measurement.Temperatures.TemperatureInstancing",
						"FromFahrenheit",
						"Temperature.FromFahrenheit"
					)
			];

		private sealed class LiteralForm
			(
				string literalOwner,
				string literalSuffix,
				string factoryOwner,
				string factoryName,
				string factoryExpression
			)
			{
				public string LiteralSuffix
					=> literalSuffix;

				public string FactoryExpression
					=> factoryExpression;

				public bool HasMember(string name)
					=> name == literalSuffix || name == factoryName;

				public bool Matches(ISymbol symbol)
					=> symbol switch
						{
							IPropertySymbol property => IsLiteral(property),
							IMethodSymbol method => IsFactory(method),
							_ => false
						};

				private bool IsLiteral(IPropertySymbol property)
					=> property.Name == literalSuffix
						&& OuterTypeName(property) == literalOwner;

				private bool IsFactory(IMethodSymbol method)
					=> method.Name == factoryName
						&& OuterTypeName(method) == factoryOwner;

				private static string? OuterTypeName(ISymbol symbol)
					=> symbol
						.ContainingType
						?.ContainingType
						?.ToDisplayString();
			}
	}