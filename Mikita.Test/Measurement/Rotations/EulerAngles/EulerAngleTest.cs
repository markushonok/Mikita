using Mikita.Measurement.Angles;
using Mikita.Measurement.Rotations;
using Mikita.Measurement.Rotations.EulerAngles;

namespace Mikita.Test.Measurement.Rotations.EulerAngles;

public static class EulerAngleTest
	{
		[Fact]
		public static void ConvertsReadingsBetweenNumericTypes()
			{
				var converted = EulerAngle<double>.From
					(
						Rotation.Of
							(
								x: 1.5f.rad,
								y: (-2.5f).rad,
								z: 3.5f.rad
							)
					);

				converted.ShouldBe
					(
						Rotation.Of
							(
								x: 1.5.rad,
								y: (-2.5).rad,
								z: 3.5.rad
							)
					);
			}
	}