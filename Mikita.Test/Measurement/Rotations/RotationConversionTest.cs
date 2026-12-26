using Mikita.Measurement.Angles;
using Mikita.Measurement.Rotations;
using Mikita.Measurement.Rotations.Quaternions;

namespace Mikita.Test.Measurement.Rotations;

public static class RotationConversionTest
	{
		[Fact]
		public static void AnglesRoundTripThroughQuaternion()
			{
				var rotation = Rotation.Of
					(
						x: 12.5f.deg,
						y: 270f.deg,
						z: (-45f).deg
					)
					.ToQuaternionYxz();

				var euler = rotation.ToEulerYxz(0.0001f);

				euler.X.Degrees.ShouldBe(12.5f, tolerance: 0.01f);
				euler.Y.Degrees.ShouldBe(-90f, tolerance: 0.01f);
				euler.Z.Degrees.ShouldBe(-45f, tolerance: 0.01f);
			}

		[Fact]
		public static void EulerConversionProducesUnitQuaternion()
			{
				var rotation = Rotation.Of
					(
						x: 20f.deg,
						y: 40f.deg,
						z: (-30f).deg
					)
					.ToQuaternionYxz();

				rotation.IsUnit(0.000001f).ShouldBeTrue();
			}

		[Fact]
		public static void GimbalLockObservationIsDeterministic()
			{
				var rotation = Rotation.Of
					(
						x: 90f.deg,
						y: 30f.deg,
						z: 0f.deg
					)
					.ToQuaternionYxz();

				var euler = rotation.ToEulerYxz(0.0001f);

				euler.X.Degrees.ShouldBe(90f, tolerance: 0.01f);
				euler.Y.Degrees.ShouldBe(30f, tolerance: 0.01f);
				euler.Z.Degrees.ShouldBe(0f, tolerance: 0.01f);
			}
	}