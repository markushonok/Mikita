using Mikita.Measurement.Temperatures;

namespace Mikita.Test.Measurement.Temperatures;

public static class TemperatureTest
	{
		[Fact]
		public static void ExposesItsKelvinReading()
			{
				var temperature = Temperature.FromKelvins(300.5);
				temperature.Kelvin.ShouldBe(300.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = Temperature.FromKelvins(300.0);
				var right = Temperature.FromKelvins(300.0);
				var other = Temperature.FromKelvins(301.0);

				left.Equals(right).ShouldBeTrue();
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ConvertsCelsiusReadings()
			{
				Temperature.FromCelsius(0.0).Kelvin.ShouldBe(273.15, tolerance: 1e-9);
				Temperature.FromCelsius(100.0).Kelvin.ShouldBe(373.15, tolerance: 1e-9);
			}

		[Fact]
		public static void ConvertsFahrenheitReadings()
			{
				Temperature.FromFahrenheit(32.0).Kelvin
					.ShouldBe(273.15, tolerance: 1e-9);
				Temperature.FromFahrenheit(212.0).Kelvin
					.ShouldBe(373.15, tolerance: 1e-9);
			}

		[Fact]
		public static void ConvertsKelvinReadingsToOtherScales()
			{
				Temperature.FromKelvins(273.15).Celsius
					.ShouldBe(0.0, tolerance: 1e-9);
				Temperature.FromKelvins(373.15).Celsius
					.ShouldBe(100.0, tolerance: 1e-9);
				Temperature.FromKelvins(273.15).Fahrenheit
					.ShouldBe(32.0, tolerance: 1e-9);
				Temperature.FromKelvins(373.15).Fahrenheit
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

				kelvin.ShouldBe(Temperature.FromKelvins(300.0));
				celsius.ShouldBe(Temperature.FromCelsius(20.0));
				fahrenheit.ShouldBe(Temperature.FromFahrenheit(68.0));
			}

		[Fact]
		public static void AppliesArithmeticToKelvinReadings()
			{
				var warm = Temperature.FromKelvins(300.0);
				var other = Temperature.FromKelvins(20.0);

				(warm + other).Kelvin.ShouldBe(320.0);
				(warm - other).Kelvin.ShouldBe(280.0);
				(warm * 2.0).Kelvin.ShouldBe(600.0);
				(warm / 2.0).Kelvin.ShouldBe(150.0);
				Temperature.FromKelvins(-5.0).MathAbs.Kelvin.ShouldBe(5.0);
			}

		[Fact]
		public static void ConvertsKelvinReadingBetweenNumericTypes()
			=> Temperature<double>
				.From(300.5f.K)
				.ShouldBe(300.5.K);
	}