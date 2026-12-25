using Mikita.Measurement.Masses;

namespace Mikita.Test.Measurement.Masses;

public static class MassTest
	{
		[Fact]
		public static void ExposesItsKilogramReading()
			{
				var mass = Mass.FromKilograms(2.5);
				mass.Kilograms.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = Mass.FromKilograms(2.5);
				var right = Mass.FromKilograms(2.5);
				var other = Mass.FromKilograms(3.0);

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
				Mass.FromKilograms(2.0).Grams.ShouldBe(2000.0, tolerance: 1e-9);
				Mass.FromGrams(500.0).Kilograms.ShouldBe(0.5, tolerance: 1e-9);
				Mass.FromTonnes(1.5).Kilograms.ShouldBe(1500.0, tolerance: 1e-9);
				Mass.FromKilograms(2.0).Tonnes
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
				var first = Mass.FromKilograms(5.0);
				var second = Mass.FromKilograms(2.0);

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