using Mikita.Math.Ranges;
using Mikita.Measurement.Rotations.Quaternions;
using Range = Mikita.Math.Ranges.Range;

namespace Mikita.Test.Measurement.Rotations.Quaternions;

public static class QuaternionComparisonTest
	{
		[Fact]
		public static void EqualComponentsAreEqual()
			{
				var left = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);
				var right = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void OrdersComponentsLexicographically()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);
				var laterZ = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 5.0);
				var laterY = Quaternion.With(w: 1.0, x: 2.0, y: 4.0, z: 0.0);
				var laterX = Quaternion.With(w: 1.0, x: 3.0, y: 0.0, z: 0.0);
				var laterW = Quaternion.With(w: 2.0, x: 0.0, y: 0.0, z: 0.0);
				var same = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				value.CompareTo(laterZ).ShouldBeLessThan(0);
				laterZ.CompareTo(value).ShouldBeGreaterThan(0);
				value.CompareTo(same).ShouldBe(0);
				((IComparable) value).CompareTo(laterW).ShouldBeLessThan(0);
				(value < laterZ).ShouldBeTrue();
				(value <= same).ShouldBeTrue();
				(laterY > value).ShouldBeTrue();
				(laterX > laterY).ShouldBeTrue();
				(laterW >= laterX).ShouldBeTrue();
				(laterZ < value).ShouldBeFalse();
			}

		[Fact]
		public static void RejectsNonQuaternionComparison()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				Should.Throw<ArgumentException>
					(
						() => value.CompareTo("other")
					);
			}

		[Fact]
		public static void RangeIncludesBothBounds()
			{
				var range = Range.Between
					(
						min: Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0),
						max: Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 5.0)
					);

				range.Includes(Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0))
					.ShouldBeTrue();
				range.Includes(Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 5.0))
					.ShouldBeTrue();
				range.Includes(Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.5))
					.ShouldBeTrue();
				range.Includes(Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 3.0))
					.ShouldBeFalse();
				range.Includes(Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 6.0))
					.ShouldBeFalse();
			}

		[Fact]
		public static void DetectsUnitQuaternionWithinTolerance()
			{
				var unit = Quaternion.With
					(
						w: 1.0,
						x: 0.0,
						y: 0.0,
						z: 0.0
					);

				unit.IsUnit(1e-12).ShouldBeTrue();
				(unit * 1.01).IsUnit(1e-6).ShouldBeFalse();
				Quaternion<double>.Zero.IsUnit(1e-6).ShouldBeFalse();
				(unit with {W = double.NaN}).IsUnit(1e-6).ShouldBeFalse();
			}

		[Fact]
		public static void DetectsZeroComponents()
			{
				var zero = Quaternion<double>.Zero;
				var nonzero = Quaternion.With(w: 0.0, x: 0.0, y: 0.0, z: 1.0);

				zero.IsZero.ShouldBeTrue();
				zero.IsNotZero.ShouldBeFalse();
				nonzero.IsZero.ShouldBeFalse();
				nonzero.IsNotZero.ShouldBeTrue();
			}
	}