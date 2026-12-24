using Mikita.Measurement.Masses;
using System.Globalization;

namespace Mikita.Test.Measurement.Masses;

public static class MassFormattingTest
	{
		[Fact]
		public static void FormatsWithKilogramUnit()
			{
				var mass = 300.0.kg;

				mass.ToString(CultureInfo.CurrentCulture)
					.EndsWith(" kg", StringComparison.Ordinal)
					.ShouldBeTrue();
				mass.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("300 kg");
			}

		[Fact]
		public static void HonorsNumericFormatAndProvider()
			{
				var mass = 300.0.kg;

				mass.ToString(format: "F2", provider: CultureInfo.InvariantCulture)
					.ShouldBe("300.00 kg");
				mass.ToString(format: "F1", provider: CultureInfo.InvariantCulture)
					.ShouldBe("300.0 kg");
			}
	}