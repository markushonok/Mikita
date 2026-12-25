using Mikita.Measurement.Lengths;

namespace Mikita.Test.Measurement.Lengths;

public static class LengthTest
	{
		[Fact]
		public static void ExposesItsMeterReading()
			{
				var length = Length.FromMeters(2.5);
				length.Meters.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = Length.FromMeters(2.5);
				var right = Length.FromMeters(2.5);
				var other = Length.FromMeters(3.0);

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
				Length.FromKilometers(1.5).Meters
					.ShouldBe(1500.0, tolerance: 1e-12);
				Length.FromCentimeters(250.0).Meters
					.ShouldBe(2.5, tolerance: 1e-12);
				Length.FromMillimeters(2500.0).Meters
					.ShouldBe(2.5, tolerance: 1e-12);
				Length.FromInches(12.0).Meters
					.ShouldBe(0.3048, tolerance: 1e-12);
				Length.FromMeters(2500.0).Kilometers
					.ShouldBe(2.5, tolerance: 1e-12);
				Length.FromMeters(2.5).Centimeters
					.ShouldBe(250.0, tolerance: 1e-12);
				Length.FromMeters(2.5).Millimeters
					.ShouldBe(2500.0, tolerance: 1e-12);
				Length.FromMeters(0.3048).Inches
					.ShouldBe(12.0, tolerance: 1e-12);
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
				var first = Length.FromMeters(5.0);
				var second = Length.FromMeters(2.0);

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