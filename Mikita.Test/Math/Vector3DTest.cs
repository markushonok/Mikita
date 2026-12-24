using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Spatial;

namespace Mikita.Test.Math;

public static class Vector3DTest
	{
		[Fact]
		public static void ExposesItsComponents()
			{
				var vector = Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0);

				vector.X.ShouldBe(1.0);
				vector.Y.ShouldBe(2.0);
				vector.Z.ShouldBe(3.0);
				vector.ShouldBe(Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0));
			}

		[Fact]
		public static void ZeroHasZeroComponents()
			{
				Vector3D<double>.Zero.IsZero.ShouldBeTrue();
				Vector3D<double>.Zero.IsNotZero.ShouldBeFalse();
				Vector.PointingTo(x: 1.0, y: 0.0, z: 0.0).IsNotZero
					.ShouldBeTrue();
			}

		[Fact]
		public static void AppliesComponentWiseArithmetic()
			{
				var first = Vector.PointingTo(x: 4.0, y: 6.0, z: 8.0);
				var second = Vector.PointingTo(x: 2.0, y: 3.0, z: 4.0);

				(first + second).ShouldBe
					(
						Vector.PointingTo(x: 6.0, y: 9.0, z: 12.0)
					);
				(first - second).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 3.0, z: 4.0)
					);
				(second * 2.0).ShouldBe
					(
						Vector.PointingTo(x: 4.0, y: 6.0, z: 8.0)
					);
				(second * first).ShouldBe
					(
						Vector.PointingTo(x: 8.0, y: 18.0, z: 32.0)
					);
				(first / 2.0).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 3.0, z: 4.0)
					);
				(first / second).ShouldBe
					(
						Vector.PointingTo(x: 2.0, y: 2.0, z: 2.0)
					);
			}

		[Fact]
		public static void ComputesLengthNormalAndDirection()
			{
				var vector = Vector.PointingTo(x: 1.0, y: 2.0, z: 2.0);
				var normal = vector.Normal;

				vector.Length.ShouldBe(3.0, tolerance: 1e-12);
				normal.X.ShouldBe(1.0 / 3.0, tolerance: 1e-12);
				normal.Y.ShouldBe(2.0 / 3.0, tolerance: 1e-12);
				normal.Z.ShouldBe(2.0 / 3.0, tolerance: 1e-12);
				Vector.PointingTo(x: -2.0, y: 0.0, z: 3.0).Sign.ShouldBe
					(
						Vector.PointingTo(x: -1.0, y: 1.0, z: 1.0)
					);
				Vector3D<double>.Zero.Normal.IsZero.ShouldBeTrue();
			}

		[Fact]
		public static void LimitsLengthAndChecksBounds()
			{
				var limited = Vector.PointingTo(x: 1.0, y: 2.0, z: 2.0)
					.LimitLengthTo(1.0);
				var min = Vector.PointingTo(x: 0.0, y: 0.0, z: 0.0);
				var max = Vector.PointingTo(x: 2.0, y: 2.0, z: 2.0);

				limited.Length.ShouldBe(1.0, tolerance: 1e-12);
				Vector.PointingTo(x: 1.0, y: 1.0, z: 1.0)
					.IsBetween(min, max).ShouldBeTrue();
				Vector.PointingTo(x: 3.0, y: 1.0, z: 1.0)
					.IsOutside(min, max).ShouldBeTrue();
			}

		[Fact]
		public static void DeconstructsAndStepsComponents()
			{
				var vector = Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0);
				var (x, y, z) = vector;
				var stepped = vector.StepTo
					(
						to: Vector.PointingTo(x: 5.0, y: 6.0, z: 7.0),
						by: Vector.PointingTo(x: 2.0, y: 2.0, z: 2.0)
					);

				x.ShouldBe(1.0);
				y.ShouldBe(2.0);
				z.ShouldBe(3.0);
				stepped.ShouldBe
					(
						Vector.PointingTo(x: 3.0, y: 4.0, z: 5.0)
					);
			}

		[Fact]
		public static void ScalarFactorySetsEveryComponent()
			=> Vector3D.Of(component: 2.0).ShouldBe
				(
					Vector.PointingTo(x: 2.0, y: 2.0, z: 2.0)
				);
	}