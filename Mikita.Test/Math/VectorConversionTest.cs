using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;

namespace Mikita.Test.Math;

public static class VectorConversionTest
	{
		[Fact]
		public static void ConvertsComponentsBetweenNumericTypes()
			{
				var planar = Vector2D<double>.From
					(
						Vector.PointingTo(x: 3f, y: 4f)
					);
				var spatial = Vector3D<double>.From
					(
						Vector.PointingTo(x: 1f, y: 2f, z: 3f)
					);

				planar.ShouldBe(Vector.PointingTo(x: 3.0, y: 4.0));
				spatial.ShouldBe(Vector.PointingTo(x: 1.0, y: 2.0, z: 3.0));
			}
	}