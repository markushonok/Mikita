using Mikita.Math.Ranges;
using Mikita.Measurement.Masses;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Masses;

public static class MassComparisonTest
	{
		[Fact]
		public static void OrdersByKilogramReading()
			{
				var light = 1.0.kg;
				var sameLight = 1.0.kg;
				var heavy = 2.0.kg;
				var sameHeavy = 2.0.kg;

				light.CompareTo(heavy).ShouldBeLessThan(0);
				heavy.CompareTo(light).ShouldBeGreaterThan(0);
				light.CompareTo(sameLight).ShouldBe(0);
				((IComparable) light).CompareTo(heavy).ShouldBeLessThan(0);
				(light < heavy).ShouldBeTrue();
				(light <= sameLight).ShouldBeTrue();
				(heavy > light).ShouldBeTrue();
				(heavy >= sameHeavy).ShouldBeTrue();
				(heavy < light).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonMassComparison()
			{
				var mass = 2.0.kg;

				Should.Throw<ArgumentException>
					(
						() => mass.CompareTo("other")
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: 1.0.kg,
						max: 3.0.kg
					);

				range.Includes(1.0.kg).ShouldBeTrue();
				range.Includes(3.0.kg).ShouldBeTrue();
				range.Includes(2.0.kg).ShouldBeTrue();
				range.Includes(0.9.kg).ShouldBeFalse();
				range.Includes(3.1.kg).ShouldBeFalse();
			}
	}