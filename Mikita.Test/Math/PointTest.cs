using Mikita.Math.Points;

namespace Mikita.Test.Math;

public static class PointTest
	{
		[Fact]
		public static void CreatesPointFromCoordinates()
			{
				var point = Point2D.With(x: 1.5, y: 2.5);

				point.X.ShouldBe(1.5);
				point.Y.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualCoordinatesAreEqual()
			{
				var left = Point2D.With(x: 1.5, y: 2.5);
				var right = Point2D.With(x: 1.5, y: 2.5);
				var other = Point2D.With(x: 2.5, y: 1.5);

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ConvertsCoordinatesBetweenNumericTypes()
			=> Point2D<double>
				.From(Point2D.With(x: 1.5f, y: -2.5f))
				.ShouldBe(Point2D.With(x: 1.5, y: -2.5));
	}