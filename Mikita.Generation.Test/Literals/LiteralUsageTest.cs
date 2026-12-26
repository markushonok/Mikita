using Mikita.Generation.Literals;
using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Test.Literals;

public static class LiteralUsageTest
	{
		[Fact]
		public static void LiteralAccessOnValueIsError()
			{
				var source = Source("LiteralAccessOnValueIsError.res.cs");

				var diagnostic = TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0011");
				diagnostic.Severity.ShouldBe(DiagnosticSeverity.Error);
				diagnostic.GetMessage().ShouldBe
					(
						MessageSource.Instance
							.TextWith
								(
									"Literals/Messages.ftl",
									"mik0011-message"
								)
							.Replace("{literal}", "rad")
							.Replace("{factory}", "Angle.FromRadians")
					);
			}

		[Fact]
		public static void ConditionalLiteralAccessOnValueIsError()
			{
				var source = Source("ConditionalLiteralAccessOnValueIsError.res.cs");

				var diagnostic = TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0011");
				diagnostic.GetMessage().ShouldBe
					(
						MessageSource.Instance
							.TextWith
								(
									"Literals/Messages.ftl",
									"mik0011-message"
								)
							.Replace("{literal}", "rad")
							.Replace("{factory}", "Angle.FromRadians")
					);
			}

		[Fact]
		public static void NumericLiteralAccessIsAllowed()
			{
				var source = Source("NumericLiteralAccessIsAllowed.res.cs");

				TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void AllLiteralFormsRejectNonLiteralReceiver()
			{
				var source = Source("AllLiteralFormsRejectNonLiteralReceiver.res.cs");

				var diagnostics = TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source);

				diagnostics.Length.ShouldBe(13);
				diagnostics.ShouldAllBe(x => x.Id == "MIK0011");
				var expected = new (string Literal, string Factory)[]
					{
						("rad", "Angle.FromRadians"),
						("deg", "Angle.FromDegrees"),
						("turns", "Angle.FromTurns"),
						("km", "Length.FromKilometers"),
						("m", "Length.FromMeters"),
						("cm", "Length.FromCentimeters"),
						("mm", "Length.FromMillimeters"),
						("t", "Mass.FromTonnes"),
						("kg", "Mass.FromKilograms"),
						("g", "Mass.FromGrams"),
						("K", "Temperature.FromKelvins"),
						("C", "Temperature.FromCelsius"),
						("F", "Temperature.FromFahrenheit")
					}
					.Select
						(
							x => MessageSource.Instance
								.TextWith
									(
										"Literals/Messages.ftl",
										"mik0011-message"
									)
								.Replace("{literal}", x.Literal)
								.Replace("{factory}", x.Factory)
						);

				diagnostics
					.Select(x => x.GetMessage())
					.ShouldBe(expected);
			}

		[Fact]
		public static void AllStaticFactoriesWarnForNumericLiteral()
			{
				var source = Source("AllStaticFactoriesWarnForNumericLiteral.res.cs");

				var diagnostics = TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source);

				diagnostics.Length.ShouldBe(13);
				diagnostics.ShouldAllBe
					(
						x => x.Id == "MIK0012"
							&& x.Severity == DiagnosticSeverity.Warning
					);
				var expected = new (string Invocation, string Literal)[]
					{
						("Angle.FromRadians(1.0)", "1.0.rad"),
						("Angle.FromDegrees(1.0)", "1.0.deg"),
						("Angle.FromTurns(1.0)", "1.0.turns"),
						("Length.FromKilometers(1.0)", "1.0.km"),
						("Length.FromMeters(1.0)", "1.0.m"),
						("Length.FromCentimeters(1.0)", "1.0.cm"),
						("Length.FromMillimeters(1.0)", "1.0.mm"),
						("Mass.FromTonnes(1.0)", "1.0.t"),
						("Mass.FromKilograms(1.0)", "1.0.kg"),
						("Mass.FromGrams(1.0)", "1.0.g"),
						("Temperature.FromKelvins(1.0)", "1.0.K"),
						("Temperature.FromCelsius(1.0)", "1.0.C"),
						("Temperature.FromFahrenheit(1.0)", "1.0.F")
					}
					.Select
						(
							x => MessageSource.Instance
								.TextWith
									(
										"Literals/Messages.ftl",
										"mik0012-message"
									)
								.Replace("{invocation}", x.Invocation)
								.Replace("{literal}", x.Literal)
						);

				diagnostics
					.Select(x => x.GetMessage())
					.ShouldBe(expected);
			}

		[Fact]
		public static void NonLiteralFactoryArgumentDoesNotWarn()
			{
				var source = Source("NonLiteralFactoryArgumentDoesNotWarn.res.cs");

				TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void SignedLiteralFactoryArgumentSuggestsParentheses()
			{
				var source = Source
					(
						"SignedLiteralFactoryArgumentSuggestsParentheses.res.cs"
					);

				var diagnostic = TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0012");
				diagnostic.GetMessage().ShouldBe
					(
						MessageSource.Instance
							.TextWith
								(
									"Literals/Messages.ftl",
									"mik0012-message"
								)
							.Replace("{invocation}", "Angle.FromDegrees(-90.0)")
							.Replace("{literal}", "(-90.0).deg")
					);
			}

		private static string Source(string name)
			=> TestCompilation.Files.At("Literals/Sources/" + name);
	}