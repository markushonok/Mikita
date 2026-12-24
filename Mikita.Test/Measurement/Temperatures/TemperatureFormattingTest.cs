using Mikita.Measurement.Temperatures;
using System.Globalization;

namespace Mikita.Test.Measurement.Temperatures;

public static class TemperatureFormattingTest
	{
		[Fact]
		public static void FormatsWithKelvinUnit()
			{
				var temperature = 300.0.K;

				temperature.ToString(CultureInfo.CurrentCulture)
					.EndsWith(" K", StringComparison.Ordinal)
					.ShouldBeTrue();
				temperature.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("300 K");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var temperature = 300.0.K;

				temperature.ToString
					(
						format: "F2",
						provider: CultureInfo.InvariantCulture
					)
					.ShouldBe("300.00 K");
				temperature.ToString
					(
						format: "F1",
						provider: CultureInfo.InvariantCulture
					)
					.ShouldBe("300.0 K");
			}
	}