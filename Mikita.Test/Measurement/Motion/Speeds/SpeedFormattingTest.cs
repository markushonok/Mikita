using Mikita.Measurement.Motion.Speeds;
using System.Globalization;

namespace Mikita.Test.Measurement.Motion.Speeds;

public static class SpeedFormattingTest
	{
		[Fact]
		public static void FormatsWithMeterPerSecondUnit()
			{
				var speed = Speed.FromMetersPerSecond(3.0);

				speed.ToString(CultureInfo.CurrentCulture)
					.EndsWith(" m/s", StringComparison.Ordinal)
					.ShouldBeTrue();
				speed.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("3 m/s");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var speed = Speed.FromMetersPerSecond(3.0);

				speed.ToString(format: "F2", provider: CultureInfo.InvariantCulture)
					.ShouldBe("3.00 m/s");
				speed.ToString(format: "F1", provider: CultureInfo.InvariantCulture)
					.ShouldBe("3.0 m/s");
			}
	}