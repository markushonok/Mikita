using Mikita.Math.Ranges;
using Mikita.Measurement.Temperatures;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Temperatures;

public static class TemperatureComparisonTest
	{
		[Fact]
		public static void OrdersByKelvinReading()
			{
				var cold = 273.15.K;
				var sameCold = 273.15.K;
				var warm = 300.0.K;
				var sameWarm = 300.0.K;

				cold.CompareTo(warm).ShouldBeLessThan(0);
				warm.CompareTo(cold).ShouldBeGreaterThan(0);
				cold.CompareTo(cold).ShouldBe(0);
				((IComparable) cold).CompareTo(warm).ShouldBeLessThan(0);
				(cold < warm).ShouldBeTrue();
				(cold <= sameCold).ShouldBeTrue();
				(warm > cold).ShouldBeTrue();
				(warm >= sameWarm).ShouldBeTrue();
				(warm < cold).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonTemperatureComparison()
			{
				var temperature = 300.0.K;

				Should.Throw<ArgumentException>
					(
						() => temperature.CompareTo(300.0)
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: 250.0.K,
						max: 300.0.K
					);

				range.Includes(250.0.K).ShouldBeTrue();
				range.Includes(300.0.K).ShouldBeTrue();
				range.Includes(275.0.K).ShouldBeTrue();
				range.Includes(249.9.K).ShouldBeFalse();
				range.Includes(300.1.K).ShouldBeFalse();
			}
	}