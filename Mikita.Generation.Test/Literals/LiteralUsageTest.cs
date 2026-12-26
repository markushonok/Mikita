using Mikita.Generation.Literals;
using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Test.Literals;

public static class LiteralUsageTest
	{
		[Fact]
		public static void LiteralAccessOnValueIsError()
			{
				const string source
					= """
						using Mikita.Measurement.Angles;

						static class Sample
							{
								static void Read(double value)
									{
										var angle = value.rad;
									}
							}
						""";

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
				const string source
					= """
						using Mikita.Measurement.Angles;

						static class Sample
							{
								static void Read(double? value)
									{
										var angle = value?.rad;
									}
							}
						""";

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
				const string source
					= """
						using Mikita.Measurement.Angles;
						using Mikita.Measurement.Lengths;
						using Mikita.Measurement.Masses;
						using Mikita.Measurement.Temperatures;

						static class Sample
							{
								static void Read()
									{
										var radians = 100.rad;
										var degrees = (-90.0).deg;
										var turns = 0.5.turns;
										var kilometers = 1.5.km;
										var meters = 2.5.m;
										var centimeters = 50.0.cm;
										var millimeters = 500.0.mm;
										var tonnes = 1.5.t;
										var kilograms = 2.5.kg;
										var grams = 5.0.g;
										var kelvin = 300.0.K;
										var celsius = 20.0.C;
										var fahrenheit = 68.0.F;
									}
							}
						""";

				TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void AllLiteralFormsRejectNonLiteralReceiver()
			{
				const string source
					= """
						using Mikita.Measurement.Angles;
						using Mikita.Measurement.Lengths;
						using Mikita.Measurement.Masses;
						using Mikita.Measurement.Temperatures;

						static class Sample
							{
								static void Read(double value)
									{
										var a = value.rad;
										var b = value.deg;
										var c = value.turns;
										var d = value.km;
										var e = value.m;
										var f = value.cm;
										var g = value.mm;
										var h = value.t;
										var i = value.kg;
										var j = value.g;
										var k = value.K;
										var l = value.C;
										var m = value.F;
									}
							}
						""";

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
				const string source
					= """
						using Mikita.Measurement.Angles;
						using Mikita.Measurement.Lengths;
						using Mikita.Measurement.Masses;
						using Mikita.Measurement.Temperatures;

						static class Sample
							{
								static void Read()
									{
										var a = Angle.FromRadians(1.0);
										var b = Angle.FromDegrees(1.0);
										var c = Angle.FromTurns(1.0);
										var d = Length.FromKilometers(1.0);
										var e = Length.FromMeters(1.0);
										var f = Length.FromCentimeters(1.0);
										var g = Length.FromMillimeters(1.0);
										var h = Mass.FromTonnes(1.0);
										var i = Mass.FromKilograms(1.0);
										var j = Mass.FromGrams(1.0);
										var k = Temperature.FromKelvins(1.0);
										var l = Temperature.FromCelsius(1.0);
										var m = Temperature.FromFahrenheit(1.0);
									}
							}
						""";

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
				const string source
					= """
						using Mikita.Measurement.Angles;
						using Mikita.Measurement.Lengths;

						static class Sample
							{
								static void Read(double value)
									{
										var angle = Angle.FromRadians(value);
										var meters = Length.FromMeters(value);
										var inches = Length.FromInches(12.0);
									}
							}
						""";

				TestCompilation
					.Analyze<LiteralUsageAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void SignedLiteralFactoryArgumentSuggestsParentheses()
			{
				const string source
					= """
						using Mikita.Measurement.Angles;

						static class Sample
							{
								static void Read()
									{
										var angle = Angle.FromDegrees(-90.0);
									}
							}
						""";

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
	}