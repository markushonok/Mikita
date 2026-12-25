using Mikita.Generation.Literals;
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
				diagnostic.GetMessage().ShouldContain("Angle.FromRadians");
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
				diagnostic.GetMessage().ShouldContain("Angle.FromRadians");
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
				diagnostics
					.Select(x => x.GetMessage())
					.ShouldBe
						([
							"The 'rad' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Angle.FromRadians' instead.",
							"The 'deg' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Angle.FromDegrees' instead.",
							"The 'turns' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Angle.FromTurns' instead.",
							"The 'km' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Length.FromKilometers' instead.",
							"The 'm' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Length.FromMeters' instead.",
							"The 'cm' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Length.FromCentimeters' instead.",
							"The 'mm' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Length.FromMillimeters' instead.",
							"The 't' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Mass.FromTonnes' instead.",
							"The 'kg' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Mass.FromKilograms' instead.",
							"The 'g' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Mass.FromGrams' instead.",
							"The 'K' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Temperature.FromKelvins' instead.",
							"The 'C' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Temperature.FromCelsius' instead.",
							"The 'F' literal can only be accessed directly"
								+ " on a numeric literal; use"
								+ " 'Temperature.FromFahrenheit' instead."
						]);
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
				diagnostics
					.Select(x => x.GetMessage())
					.ShouldBe
						([
							"'Angle.FromRadians(1.0)' can be written as"
								+ " '1.0.rad'.",
							"'Angle.FromDegrees(1.0)' can be written as"
								+ " '1.0.deg'.",
							"'Angle.FromTurns(1.0)' can be written as"
								+ " '1.0.turns'.",
							"'Length.FromKilometers(1.0)' can be written as"
								+ " '1.0.km'.",
							"'Length.FromMeters(1.0)' can be written as"
								+ " '1.0.m'.",
							"'Length.FromCentimeters(1.0)' can be written as"
								+ " '1.0.cm'.",
							"'Length.FromMillimeters(1.0)' can be written as"
								+ " '1.0.mm'.",
							"'Mass.FromTonnes(1.0)' can be written as"
								+ " '1.0.t'.",
							"'Mass.FromKilograms(1.0)' can be written as"
								+ " '1.0.kg'.",
							"'Mass.FromGrams(1.0)' can be written as"
								+ " '1.0.g'.",
							"'Temperature.FromKelvins(1.0)' can be written as"
								+ " '1.0.K'.",
							"'Temperature.FromCelsius(1.0)' can be written as"
								+ " '1.0.C'.",
							"'Temperature.FromFahrenheit(1.0)' can be written as"
								+ " '1.0.F'."
						]);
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
				diagnostic.GetMessage().ShouldContain("'(-90.0).deg'");
			}
	}