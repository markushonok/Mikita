using Mikita.Measurement.Rotations.Quaternions;
using System.Globalization;

namespace Mikita.Test.Measurement.Rotations.Quaternions;

public static class QuaternionFormattingTest
	{
		[Fact]
		public static void FormatsWithProvider()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				value.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("(1, 2, 3, 4)");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				value.ToString(format: "F2", provider: CultureInfo.InvariantCulture)
					.ShouldBe("(1.00, 2.00, 3.00, 4.00)");
				value.ToString(format: "F1", provider: CultureInfo.InvariantCulture)
					.ShouldBe("(1.0, 2.0, 3.0, 4.0)");
			}
	}