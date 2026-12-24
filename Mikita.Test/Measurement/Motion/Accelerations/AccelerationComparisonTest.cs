using Mikita.Math.Ranges;
using Mikita.Measurement.Motion.Accelerations;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Motion.Accelerations;

public static class AccelerationComparisonTest
	{
		[Fact]
		public static void OrdersByReading()
			{
				var lower = Acceleration.FromMetersPerSecondSquared(1.0);
				var sameLower = Acceleration.FromMetersPerSecondSquared(1.0);
				var higher = Acceleration.FromMetersPerSecondSquared(2.0);
				var sameHigher = Acceleration.FromMetersPerSecondSquared(2.0);

				lower.CompareTo(higher).ShouldBeLessThan(0);
				higher.CompareTo(lower).ShouldBeGreaterThan(0);
				lower.CompareTo(sameLower).ShouldBe(0);
				((IComparable) lower).CompareTo(higher).ShouldBeLessThan(0);
				(lower < higher).ShouldBeTrue();
				(lower <= sameLower).ShouldBeTrue();
				(higher > lower).ShouldBeTrue();
				(higher >= sameHigher).ShouldBeTrue();
				(higher < lower).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonAccelerationComparison()
			{
				var acceleration = Acceleration.FromMetersPerSecondSquared(2.0);

				Should.Throw<ArgumentException>
					(
						() => acceleration.CompareTo("other")
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: Acceleration.FromMetersPerSecondSquared(1.0),
						max: Acceleration.FromMetersPerSecondSquared(3.0)
					);

				range
					.Includes(Acceleration.FromMetersPerSecondSquared(1.0))
					.ShouldBeTrue();
				range
					.Includes(Acceleration.FromMetersPerSecondSquared(3.0))
					.ShouldBeTrue();
				range
					.Includes(Acceleration.FromMetersPerSecondSquared(0.9))
					.ShouldBeFalse();
			}
	}