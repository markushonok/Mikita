using Mikita.Math.Sizes;
using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Planar;

namespace Mikita.Test.Math;

public static class Vector2DTest
	{
		[Fact]
		public static void ExposesItsComponents()
			{
				var vector = Vector.PointingTo(x: 3.0, y: 4.0);

				vector.X.ShouldBe(3.0);
				vector.Y.ShouldBe(4.0);
				vector.ShouldBe(Vector.PointingTo(x: 3.0, y: 4.0));
			}

		[Fact]
		public static void ZeroHasZeroComponents()
			{
				Vector2D<double>.Zero.IsZero.ShouldBeTrue();
				Vector2D<double>.Zero.IsNotZero.ShouldBeFalse();
				Vector.PointingTo(x: 1.0, y: 0.0).IsNotZero.ShouldBeTrue();
			}

		[Fact]
		public static void AppliesComponentWiseArithmetic()
			{
				var first = Vector.PointingTo(x: 4.0, y: 6.0);
				var second = Vector.PointingTo(x: 2.0, y: 3.0);
				var size = Size.Of(x: 2.0, y: 3.0);

				(first + second).ShouldBe
					(
						Vector.PointingTo(x: 6.0, y: 9.0)
					);
				(first - second).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 3.0)
					);
				(second * 2.0).ShouldBe
					(
						Vector.PointingTo(x: 4.0, y: 6.0)
					);
				(second * first).ShouldBe
					(
						Vector.PointingTo(x: 8.0, y: 18.0)
					);
				(first / 2.0).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 3.0)
					);
				(first / size).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 2.0)
					);
				(first / second).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 2.0)
					);
			}

		[Fact]
		public static void ComputesLengthNormalAndDirection()
			{
				var vector = Vector.PointingTo(x: 3.0, y: 4.0);
				var normal = vector.Normal;

				vector.Length.ShouldBe(5.0, tolerance: 1e-12);
				normal.X.ShouldBe(0.6, tolerance: 1e-12);
				normal.Y.ShouldBe(0.8, tolerance: 1e-12);
				Vector.PointingTo(x: -2.0, y: 0.0).Sign.ShouldBe
					(
						Vector.PointingTo(x: -1.0, y: 1.0)
					);
				vector.Point.X.ShouldBe(3.0);
				vector.Point.Y.ShouldBe(4.0);
			}

		[Fact]
		public static void LimitsLengthToMaximum()
			{
				var limited = Vector.PointingTo(x: 3.0, y: 4.0)
					.LimitLengthTo(1.0);

				limited.Length.ShouldBe(1.0, tolerance: 1e-12);
			}

		[Fact]
		public static void ComputesMiddleAndComponentAverage()
			{
				var first = Vector.PointingTo(x: 1.0, y: 2.0);
				var second = Vector.PointingTo(x: 3.0, y: 4.0);
				var collection = new[] { first, second };

				Vector.InMiddleBetween(first, second).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 3.0)
					);
				Vector.InMiddleBetween(collection).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 3.0)
					);
			}
	}