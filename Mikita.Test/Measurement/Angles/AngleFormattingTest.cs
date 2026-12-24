using Mikita.Measurement.Angles;
using System.Globalization;

namespace Mikita.Test.Measurement.Angles;

public static class AngleFormattingTest
	{
		[Fact]
		public static void FormatsWithDegreeSymbol()
			{
				var angle = Angle.FromRadians(System.Math.PI);

				angle.ToString(CultureInfo.CurrentCulture)
					.EndsWith("°", StringComparison.Ordinal)
					.ShouldBeTrue();
				angle.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("180°");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var angle = Angle.FromRadians(System.Math.PI);

				angle.ToString(format: "F2", provider: CultureInfo.InvariantCulture)
					.ShouldBe("180.00°");
				angle.ToString(format: "F1", provider: CultureInfo.InvariantCulture)
					.ShouldBe("180.0°");
			}
	}