using Mikita.Math.Matrices;

namespace Mikita.Test.Math;

public static class MatrixTest
	{
		[Fact]
		public static void ExposesElementsByCoordinate()
			{
				var matrix = Matrix.With
					(
						new[,]
							{
								{1, 2},
								{3, 4}
							}
					);

				matrix[0, 0].ShouldBe(1);
				matrix[1, 0].ShouldBe(3);
				matrix[0, 1].ShouldBe(2);
				matrix[1, 1].ShouldBe(4);
			}
	}