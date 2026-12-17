using Mikita.Math.Aabbs;
using Mikita.Math.Vectors.Planar;

namespace Mikita.Test.Math;

public static class AabbTest
	{
		[Fact]
		public static void AabbExposesItsBounds()
			{
				var min = new ValueVector2D<int>(2, 3);
				var max = new ValueVector2D<int>(10, 20);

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
						new ValueVector2D<int>(0, 10),
						new ValueVector2D<int>(20, 30)
					);

				aabb.Center().ShouldBe(new Vector2D<int>(10, 20));
			}
	}