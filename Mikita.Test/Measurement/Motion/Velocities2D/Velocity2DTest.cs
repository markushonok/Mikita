using Mikita.Measurement.Motion;
using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Motion.Velocities2D;

namespace Mikita.Test.Measurement.Motion.Velocities2D;

public static class Velocity2DTest
	{
		[Fact]
		public static void ExposesSpeedsAlongBothAxes()
			{
				var velocity = Velocity.With
					(
						x: Speed.FromMetersPerSecond(1.0),
						y: Speed.FromMetersPerSecond(2.0)
					);

				velocity.X.ShouldBe(Speed.FromMetersPerSecond(1.0));
				velocity.Y.ShouldBe(Speed.FromMetersPerSecond(2.0));
			}

		[Fact]
		public static void ZeroHasZeroSpeedOnBothAxes()
			{
				Velocity2D<double>.Zero.X.IsZero.ShouldBeTrue();
				Velocity2D<double>.Zero.Y.IsZero.ShouldBeTrue();
				Velocity2D<double>.Zero.IsZero.ShouldBeTrue();
				Velocity2D<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void ConvertsSpeedsBetweenNumericTypes()
			{
				var converted = Velocity2D<double>.From
					(
						Velocity.With
							(
								x: Speed.FromMetersPerSecond(1f),
								y: Speed.FromMetersPerSecond(2f)
							)
					);

				converted.ShouldBe
					(
						Velocity.With
							(
								x: Speed.FromMetersPerSecond(1.0),
								y: Speed.FromMetersPerSecond(2.0)
							)
					);
			}
	}