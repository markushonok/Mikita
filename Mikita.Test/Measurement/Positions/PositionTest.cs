using Mikita.Measurement.Lengths;
using Mikita.Measurement.Positions;

namespace Mikita.Test.Measurement.Positions;

public static class PositionTest
	{
		[Fact]
		public static void ConvertsReadingsBetweenNumericTypes()
			{
				var planar = Position2D<double>.From
					(
						Position.At(x: 1.5f.m, y: (-2.5f).m)
					);
				var spatial = Position3D<double>.From
					(
						Position.At
							(
								x: 1.5f.m,
								y: (-2.5f).m,
								z: 3.5f.m
							)
					);

				planar.ShouldBe
					(
						Position.At(x: 1.5.m, y: (-2.5).m)
					);
				spatial.ShouldBe
					(
						Position.At(x: 1.5.m, y: (-2.5).m, z: 3.5.m)
					);
			}
	}