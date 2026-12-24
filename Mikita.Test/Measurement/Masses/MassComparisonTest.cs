using Mikita.Math.Ranges;
using Mikita.Measurement.Masses;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Masses;

public static class MassComparisonTest
	{
		[Fact]
		public static void OrdersByKilogramReading()
			{
				var light = Mass.FromKilograms(1.0);
				var sameLight = Mass.FromKilograms(1.0);
				var heavy = Mass.FromKilograms(2.0);
				var sameHeavy = Mass.FromKilograms(2.0);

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
				var mass = Mass.FromKilograms(2.0);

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
						min: Mass.FromKilograms(1.0),
						max: Mass.FromKilograms(3.0)
					);

				range.Includes(Mass.FromKilograms(1.0)).ShouldBeTrue();
				range.Includes(Mass.FromKilograms(3.0)).ShouldBeTrue();
				range.Includes(Mass.FromKilograms(2.0)).ShouldBeTrue();
				range.Includes(Mass.FromKilograms(0.9)).ShouldBeFalse();
				range.Includes(Mass.FromKilograms(3.1)).ShouldBeFalse();
			}
	}