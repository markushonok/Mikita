using Mikita.Math.Aabbs;
using Mikita.Math.Vectors;

namespace Mikita.Test.Math;

public static class AabbTest
	{
		[Fact]
		public static void AabbExposesItsBounds()
			{
				var min = Vector.PointingTo(x: 2, y: 3);
				var max = Vector.PointingTo(x: 10, y: 20);

				var aabb = Aabb.With(min, max);

				aabb.Min.ShouldBe(min);
				aabb.Max.ShouldBe(max);

				aabb.Min.X.ShouldBe(min.X);
				aabb.Max.Y.ShouldBe(max.Y);
			}

		[Fact]
		public static void CenterIsHalfwayBetweenTheBounds()
			{
				var aabb = Aabb.With
					(
						min: Vector.PointingTo(x: 0, y: 10),
						max: Vector.PointingTo(x: 20, y: 30)
					);

				aabb.Center().ShouldBe(Vector.PointingTo(x: 10, y: 20));
			}

		[Fact]
		public static void DetectsZeroExtentPoint()
			{
				var point = Aabb.With
					(
						min: Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0),
						max: Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0)
					);
				var line = Aabb.With
					(
						min: Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0),
						max: Vector.PointingTo(x: 2.0, y: 2.0, z: 3.0)
					);

				point.IsPoint.ShouldBeTrue();
				line.IsPoint.ShouldBeFalse();
			}

		[Fact]
		public static void CoversContainedBoundsAndPoints()
			{
				var outer = Aabb.With
					(
						min: Vector.PointingTo(x: 0.0, y: 0.0, z: 0.0),
						max: Vector.PointingTo(x: 4.0, y: 6.0, z: 8.0)
					);
				var inner = Aabb.With
					(
						min: Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0),
						max: Vector.PointingTo(x: 2.0, y: 3.0, z: 4.0)
					);

				outer.Covers(inner).ShouldBeTrue();
				outer.Covers(Vector.PointingTo(x: 2.0, y: 2.0, z: 2.0))
					.ShouldBeTrue();
				outer.Covers(Vector.PointingTo(x: 5.0, y: 2.0, z: 2.0))
					.ShouldBeFalse();
				outer.Size.ShouldBe
					(
						Vector.PointingTo(x: 4.0, y: 6.0, z: 8.0)
					);
				outer.MaxLength.ShouldBe(8.0);
			}

		[Fact]
		public static void SplitsIntoOctants()
			{
				var aabb = Aabb.With
					(
						min: Vector.PointingTo(x: 0, y: 0, z: 0),
						max: Vector.PointingTo(x: 2, y: 4, z: 6)
					);

				var octant = aabb.OctantAt
					(
						x: 1,
						y: 0,
						z: 1
					);

				octant.Min.ShouldBe(Vector.PointingTo(x: 1, y: 0, z: 3));
				octant.Max.ShouldBe(Vector.PointingTo(x: 2, y: 2, z: 6));
			}

		[Fact]
		public static void ConvertsBoundsBetweenNumericTypes()
			{
				var planar = Aabb.With
					(
						min: Vector.PointingTo(x: 1f, y: 2f),
						max: Vector.PointingTo(x: 3f, y: 4f)
					);
				var spatial = Aabb.With
					(
						min: Vector.PointingTo(x: 1f, y: 2f, z: 3f),
						max: Vector.PointingTo(x: 4f, y: 5f, z: 6f)
					);

				Aabb2D<double>.From(planar).ShouldBe
					(
						Aabb.With
							(
								min: Vector.PointingTo(x: 1.0, y: 2.0),
								max: Vector.PointingTo(x: 3.0, y: 4.0)
							)
					);
				Aabb3D<double>.From(spatial).ShouldBe
					(
						Aabb.With
							(
								min: Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0),
								max: Vector.PointingTo(x: 4.0, y: 5.0, z: 6.0)
							)
					);
			}
	}