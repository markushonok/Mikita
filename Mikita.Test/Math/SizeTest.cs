using Mikita.Math.Sizes;
using Mikita.Math.Vectors;

namespace Mikita.Test.Math;

public static class SizeTest
	{
		[Fact]
		public static void ExposesItsCoordinates()
			{
				var size = Size.Of(x: 2.5, y: 3.5);

				size.X.ShouldBe(2.5);
				size.Y.ShouldBe(3.5);
			}

		[Fact]
		public static void ZeroHasZeroCoordinates()
			{
				Size2D<double>.Zero.X.ShouldBe(0.0);
				Size2D<double>.Zero.Y.ShouldBe(0.0);
				Size2D<double>.Zero.IsZero.ShouldBeTrue();
				Size2D<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void SquareUsesWidthForBothCoordinates()
			=> Size2D.Of(width: 4.0).ShouldBe(Size.Of(x: 4.0, y: 4.0));

		[Fact]
		public static void IntersectsBySmallerDimensions()
			{
				var first = Size.Of(x: 1.0, y: 4.0);
				var second = Size.Of(x: 2.0, y: 3.0);

				Size.IntersectionOf(first, second)
					.ShouldBe(Size.Of(x: 1.0, y: 3.0));
			}

		[Fact]
		public static void ConvertsToVectorAndIntegers()
			{
				var size = Size.Of(x: 2.0, y: 3.0);

				size.AsVector.ShouldBe(Vector.PointingTo(x: 2.0, y: 3.0));
				size.ToInt.ShouldBe(Size.Of(x: 2, y: 3));
			}

		[Fact]
		public static void DiagonalReflectsBothDimensions()
			=> Size.Of(x: 3.0, y: 4.0).Diagonal.ShouldBe(5.0, tolerance: 1e-12);

		[Fact]
		public static void ConvertsCoordinatesBetweenNumericTypes()
			=> Size2D<double>
				.From(Size.Of(x: 2.5f, y: 3.5f))
				.ShouldBe(Size.Of(x: 2.5, y: 3.5));
	}