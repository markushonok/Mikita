using Mikita.Measurement.Motion.Accelerations;
using System.Globalization;

namespace Mikita.Test.Measurement.Motion.Accelerations;

public static class AccelerationFormattingTest
	{
		[Fact]
		public static void FormatsWithMeterPerSecondSquaredUnit()
			{
				var acceleration = Acceleration.FromMetersPerSecondSquared(3.0);

				acceleration.ToString(CultureInfo.CurrentCulture)
					.EndsWith(" m/s²", StringComparison.Ordinal)
					.ShouldBeTrue();
				acceleration.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("3 m/s²");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var acceleration = Acceleration.FromMetersPerSecondSquared(3.0);

				acceleration
					.ToString
						(
							format: "F2",
							provider: CultureInfo.InvariantCulture
						)
					.ShouldBe("3.00 m/s²");
				acceleration
					.ToString
						(
							format: "F1",
							provider: CultureInfo.InvariantCulture
						)
					.ShouldBe("3.0 m/s²");
			}
	}