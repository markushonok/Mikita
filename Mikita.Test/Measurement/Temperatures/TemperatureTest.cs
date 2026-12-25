using Mikita.Measurement.Temperatures;

namespace Mikita.Test.Measurement.Temperatures;

public static class TemperatureTest
	{
		[Fact]
		public static void ExposesItsKelvinReading()
			{
				var temperature = 300.5.K;
				temperature.Kelvin.ShouldBe(300.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = 300.0.K;
				var right = 300.0.K;
				var other = 301.0.K;

				left.Equals(right).ShouldBeTrue();
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ConvertsCelsiusReadings()
			{
				var freezing = 0.0;
				var boiling = 100.0;

				Temperature.FromCelsius(freezing).Kelvin
					.ShouldBe(273.15, tolerance: 1e-9);
				Temperature.FromCelsius(boiling).Kelvin
					.ShouldBe(373.15, tolerance: 1e-9);
			}

		[Fact]
		public static void ConvertsFahrenheitReadings()
			{
				var freezing = 32.0;
				var boiling = 212.0;

				Temperature.FromFahrenheit(freezing).Kelvin
					.ShouldBe(273.15, tolerance: 1e-9);
				Temperature.FromFahrenheit(boiling).Kelvin
					.ShouldBe(373.15, tolerance: 1e-9);
			}

		[Fact]
		public static void ConvertsKelvinReadingsToOtherScales()
			{
				273.15.K.Celsius
					.ShouldBe(0.0, tolerance: 1e-9);
				373.15.K.Celsius
					.ShouldBe(100.0, tolerance: 1e-9);
				273.15.K.Fahrenheit
					.ShouldBe(32.0, tolerance: 1e-9);
				373.15.K.Fahrenheit
					.ShouldBe(212.0, tolerance: 1e-9);
			}

		[Fact]
		public static void DefinesWaterFreezingPoint()
			{
				Temperature<double>.WaterFreezingPoint.Kelvin
					.ShouldBe(273.15, tolerance: 1e-9);
			}

		[Fact]
		public static void LiteralsUseTheirDeclaredScale()
			{
				var kelvin = 300.0.K;
				var celsius = 20.0.C;
				var fahrenheit = 68.0.F;

				kelvin.Kelvin.ShouldBe(300.0);
				celsius.Kelvin.ShouldBe(293.15, tolerance: 1e-9);
				fahrenheit.Kelvin.ShouldBe(293.15, tolerance: 1e-9);
			}

		[Fact]
		public static void AppliesArithmeticToKelvinReadings()
			{
				var warm = 300.0.K;
				var other = 20.0.K;

				(warm + other).Kelvin.ShouldBe(320.0);
				(warm - other).Kelvin.ShouldBe(280.0);
				(warm * 2.0).Kelvin.ShouldBe(600.0);
				(warm / 2.0).Kelvin.ShouldBe(150.0);
				(-5.0).K.MathAbs.Kelvin.ShouldBe(5.0);
			}

		[Fact]
		public static void ConvertsKelvinReadingBetweenNumericTypes()
			=> Temperature<double>
				.From(300.5f.K)
				.ShouldBe(300.5.K);
	}