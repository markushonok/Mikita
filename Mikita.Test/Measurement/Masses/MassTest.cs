using Mikita.Measurement.Masses;

namespace Mikita.Test.Measurement.Masses;

public static class MassTest
	{
		[Fact]
		public static void ExposesItsKilogramReading()
			{
				var mass = 2.5.kg;
				mass.Kilograms.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = 2.5.kg;
				var right = 2.5.kg;
				var other = 3.0.kg;

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void GramLiteralConvertsToKilograms()
			=> 5.0.g.Kilograms.ShouldBe(0.005, tolerance: 1e-12);

		[Fact]
		public static void KilogramLiteralStoresItsReading()
			=> 2.5.kg.Kilograms.ShouldBe(2.5);

		[Fact]
		public static void TonneLiteralConvertsToKilograms()
			=> 1.5.t.Kilograms.ShouldBe(1500.0);

		[Fact]
		public static void CreatesMassFromUnitsAndConvertsBack()
			{
				var kilograms = 2.0;
				var grams = 500.0;
				var tonnes = 1.5;

				Mass.FromKilograms(kilograms).Grams
					.ShouldBe(2000.0, tolerance: 1e-9);
				Mass.FromGrams(grams).Kilograms
					.ShouldBe(0.5, tolerance: 1e-9);
				Mass.FromTonnes(tonnes).Kilograms
					.ShouldBe(1500.0, tolerance: 1e-9);
				Mass.FromKilograms(kilograms).Tonnes
					.ShouldBe(0.002, tolerance: 1e-12);
			}

		[Fact]
		public static void ZeroHasZeroReading()
			{
				Mass<double>.Zero.Kilograms.ShouldBe(0.0);
				Mass<double>.Zero.IsZero.ShouldBeTrue();
				Mass<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void AppliesArithmeticToKilogramReadings()
			{
				var first = 5.0.kg;
				var second = 2.0.kg;

				(first + second).Kilograms.ShouldBe(7.0);
				(first - second).Kilograms.ShouldBe(3.0);
				(first * 2.0).Kilograms.ShouldBe(10.0);
				(first / 2.0).Kilograms.ShouldBe(2.5);
			}

		[Fact]
		public static void ConvertsKilogramReadingBetweenNumericTypes()
			{
				var converted = Mass<double>.From(2.5f.kg);
				converted.ShouldBe(2.5.kg);
			}
	}