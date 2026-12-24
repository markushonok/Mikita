using Mikita.Measurement.Lengths;
using System.Globalization;

namespace Mikita.Test.Measurement.Lengths;

public static class LengthFormattingTest
	{
		[Fact]
		public static void FormatsWithMeterUnit()
			{
				var length = 300.0.m;

				length.ToString(CultureInfo.CurrentCulture)
					.EndsWith(" m", StringComparison.Ordinal)
					.ShouldBeTrue();
				length.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("300 m");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var length = 300.0.m;

				length.ToString(format: "F2", provider: CultureInfo.InvariantCulture)
					.ShouldBe("300.00 m");
				length.ToString(format: "F1", provider: CultureInfo.InvariantCulture)
					.ShouldBe("300.0 m");
			}
	}