using Mikita.Math.Ranges;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Math;

public static class RangeTest
	{
		[Fact]
		public static void IncludesBothBoundsAndInterior()
			{
				var range = Range.Between(min: 1.0, max: 3.0);

				range.Includes(1.0).ShouldBeTrue();
				range.Includes(3.0).ShouldBeTrue();
				range.Includes(2.0).ShouldBeTrue();
				range.Includes(0.9).ShouldBeFalse();
				range.Includes(3.1).ShouldBeFalse();
			}

		[Fact]
		public static void PointRangeContainsOnlyItsValue()
			{
				var range = Range.Point(position: 5.0);

				range.Includes(5.0).ShouldBeTrue();
				range.Includes(4.9).ShouldBeFalse();
				range.Includes(5.1).ShouldBeFalse();
			}

		[Fact]
		public static void FullRangeUsesTypeLimits()
			{
				var range = int.Range;

				range.Min.ShouldBe(int.MinValue);
				range.Max.ShouldBe(int.MaxValue);
			}
	}