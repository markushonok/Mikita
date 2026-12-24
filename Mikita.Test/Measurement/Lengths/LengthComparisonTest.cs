using Mikita.Math.Ranges;
using Mikita.Measurement.Lengths;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Lengths;

public static class LengthComparisonTest
	{
		[Fact]
		public static void OrdersByMeterReading()
			{
				var shorter = Length.FromMeters(1.0);
				var sameShorter = Length.FromMeters(1.0);
				var longer = Length.FromMeters(2.0);
				var sameLonger = Length.FromMeters(2.0);

				shorter.CompareTo(longer).ShouldBeLessThan(0);
				longer.CompareTo(shorter).ShouldBeGreaterThan(0);
				shorter.CompareTo(sameShorter).ShouldBe(0);
				((IComparable) shorter).CompareTo(longer)
					.ShouldBeLessThan(0);
				(shorter < longer).ShouldBeTrue();
				(shorter <= sameShorter).ShouldBeTrue();
				(longer > shorter).ShouldBeTrue();
				(longer >= sameLonger).ShouldBeTrue();
				(longer < shorter).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonLengthComparison()
			{
				var length = Length.FromMeters(2.0);

				Should.Throw<ArgumentException>
					(
						() => length.CompareTo("other")
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: 1.0.m,
						max: 3.0.m
					);

				range.Includes(1.0.m).ShouldBeTrue();
				range.Includes(3.0.m).ShouldBeTrue();
				range.Includes(2.0.m).ShouldBeTrue();
				range.Includes(0.9.m).ShouldBeFalse();
				range.Includes(3.1.m).ShouldBeFalse();
			}
	}