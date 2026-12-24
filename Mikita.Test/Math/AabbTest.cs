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

				var bounds = (IAabb2D<int>) aabb;
				bounds.Min.X.ShouldBe(min.X);
				bounds.Max.Y.ShouldBe(max.Y);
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
	}