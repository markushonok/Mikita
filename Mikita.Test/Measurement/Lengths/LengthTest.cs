using Mikita.Measurement.Lengths;

namespace Mikita.Test.Measurement.Lengths;

public static class LengthTest
	{
		[Fact]
		public static void ExposesItsMeterReading()
			{
				var length = 2.5.m;
				length.Meters.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = 2.5.m;
				var right = 2.5.m;
				var other = 3.0.m;

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void LiteralsUseTheirDeclaredUnit()
			{
				var meters = 2.5.m;
				var kilometers = 1.5.km;
				var centimeters = 50.0.cm;
				var millimeters = 500.0.mm;

				meters.Meters.ShouldBe(2.5);
				kilometers.Meters.ShouldBe(1500.0);
				centimeters.Meters.ShouldBe(0.5);
				millimeters.Meters.ShouldBe(0.5);
			}

		[Fact]
		public static void CreatesLengthFromUnitsAndConvertsBack()
			{
				var kilometers = 1.5;
				var centimeters = 250.0;
				var millimeters = 2500.0;
				var inches = 12.0;
				var longMeters = 2500.0;
				var meters = 2.5;
				var inchesInMeters = 0.3048;

				Length.FromKilometers(kilometers).Meters
					.ShouldBe(1500.0, tolerance: 1e-12);
				Length.FromCentimeters(centimeters).Meters
					.ShouldBe(meters, tolerance: 1e-12);
				Length.FromMillimeters(millimeters).Meters
					.ShouldBe(meters, tolerance: 1e-12);
				Length.FromInches(inches).Meters
					.ShouldBe(inchesInMeters, tolerance: 1e-12);
				Length.FromMeters(longMeters).Kilometers
					.ShouldBe(meters, tolerance: 1e-12);
				Length.FromMeters(meters).Centimeters
					.ShouldBe(centimeters, tolerance: 1e-12);
				Length.FromMeters(meters).Millimeters
					.ShouldBe(millimeters, tolerance: 1e-12);
				Length.FromMeters(inchesInMeters).Inches
					.ShouldBe(inches, tolerance: 1e-12);
			}

		[Fact]
		public static void ZeroHasZeroReading()
			{
				Length<double>.Zero.Meters.ShouldBe(0.0);
				Length<double>.Zero.IsZero.ShouldBeTrue();
				Length<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void AppliesArithmeticToMeterReadings()
			{
				var first = 5.0.m;
				var second = 2.0.m;

				(first + second).Meters.ShouldBe(7.0);
				(first - second).Meters.ShouldBe(3.0);
				(-first).Meters.ShouldBe(-5.0);
				(first * 2.0).Meters.ShouldBe(10.0);
				(first / 2.0).Meters.ShouldBe(2.5);
				(first / second).ShouldBe(2.5);
			}

		[Fact]
		public static void ConvertsMeterReadingBetweenNumericTypes()
			{
				var converted = Length<double>.From(2.5f.m);

				converted.ShouldBe(2.5.m);
			}
	}