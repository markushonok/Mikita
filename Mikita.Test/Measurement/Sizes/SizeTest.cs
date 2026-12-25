using Mikita.Measurement.Lengths;
using Mikita.Measurement.Sizes;

namespace Mikita.Test.Measurement.Sizes;

public static class SizeTest
	{
		[Fact]
		public static void ConvertsReadingsBetweenNumericTypes()
			{
				var planar = Size2D<double>.From
					(
						Size.Of(width: 1.5f.m, height: 2.5f.m)
					);
				var spatial = Size3D<double>.From
					(
						Size.Of
							(
								width: 1.5f.m,
								height: 2.5f.m,
								depth: 3.5f.m
							)
					);

				planar.ShouldBe
					(
						Size.Of(width: 1.5.m, height: 2.5.m)
					);
				spatial.ShouldBe
					(
						Size.Of
							(
								width: 1.5.m,
								height: 2.5.m,
								depth: 3.5.m
							)
					);
			}
	}