using Mikita.Math.Ranges;
using Mikita.Measurement.Angles;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Angles;

public static class AngleComparisonTest
	{
		[Fact]
		public static void OrdersByRadianReading()
			{
				var smaller = 0.5.rad;
				var sameSmaller = 0.5.rad;
				var larger = 1.5.rad;
				var sameLarger = 1.5.rad;

				smaller.CompareTo(larger).ShouldBeLessThan(0);
				larger.CompareTo(smaller).ShouldBeGreaterThan(0);
				smaller.CompareTo(sameSmaller).ShouldBe(0);
				((IComparable) smaller).CompareTo(larger)
					.ShouldBeLessThan(0);
				(smaller < larger).ShouldBeTrue();
				(smaller <= sameSmaller).ShouldBeTrue();
				(larger > smaller).ShouldBeTrue();
				(larger >= sameLarger).ShouldBeTrue();
				(larger < smaller).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonAngleComparison()
			{
				var angle = 1.0.rad;

				Should.Throw<ArgumentException>
					(
						() => angle.CompareTo("other")
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: 0.0.deg,
						max: 90.0.deg
					);

				range.Includes(0.0.deg).ShouldBeTrue();
				range.Includes(90.0.deg).ShouldBeTrue();
				range.Includes(45.0.deg).ShouldBeTrue();
				range.Includes((-1.0).deg).ShouldBeFalse();
				range.Includes(91.0.deg).ShouldBeFalse();
			}
	}