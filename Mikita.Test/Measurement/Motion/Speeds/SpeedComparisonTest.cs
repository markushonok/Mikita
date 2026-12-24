using Mikita.Math.Ranges;
using Mikita.Measurement.Motion.Speeds;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Motion.Speeds;

public static class SpeedComparisonTest
	{
		[Fact]
		public static void OrdersByMeterPerSecondReading()
			{
				var slower = Speed.FromMetersPerSecond(1.0);
				var sameSlower = Speed.FromMetersPerSecond(1.0);
				var faster = Speed.FromMetersPerSecond(2.0);
				var sameFaster = Speed.FromMetersPerSecond(2.0);

				slower.CompareTo(faster).ShouldBeLessThan(0);
				faster.CompareTo(slower).ShouldBeGreaterThan(0);
				slower.CompareTo(sameSlower).ShouldBe(0);
				((IComparable) slower).CompareTo(faster)
					.ShouldBeLessThan(0);
				(slower < faster).ShouldBeTrue();
				(slower <= sameSlower).ShouldBeTrue();
				(faster > slower).ShouldBeTrue();
				(faster >= sameFaster).ShouldBeTrue();
				(faster < slower).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonSpeedComparison()
			{
				var speed = Speed.FromMetersPerSecond(2.0);

				Should.Throw<ArgumentException>
					(
						() => speed.CompareTo("other")
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: Speed.FromMetersPerSecond(1.0),
						max: Speed.FromMetersPerSecond(3.0)
					);

				range.Includes(Speed.FromMetersPerSecond(1.0))
					.ShouldBeTrue();
				range.Includes(Speed.FromMetersPerSecond(3.0))
					.ShouldBeTrue();
				range.Includes(Speed.FromMetersPerSecond(0.9))
					.ShouldBeFalse();
			}
	}