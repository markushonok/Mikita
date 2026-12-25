using Mikita.Measurement.Lengths;
using Mikita.Measurement.Motion;
using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Motion.Velocities3D;
using Mikita.Measurement.Positions;

namespace Mikita.Test.Measurement.Motion.Velocities3D;

public static class Velocity3DTest
	{
		[Fact]
		public static void ExposesSpeedsAlongAllAxes()
			{
				var velocity = Velocity.With
					(
						x: Speed.FromMetersPerSecond(1.0),
						y: Speed.FromMetersPerSecond(2.0),
						z: Speed.FromMetersPerSecond(3.0)
					);

				velocity.X.ShouldBe(Speed.FromMetersPerSecond(1.0));
				velocity.Y.ShouldBe(Speed.FromMetersPerSecond(2.0));
				velocity.Z.ShouldBe(Speed.FromMetersPerSecond(3.0));
			}

		[Fact]
		public static void ZeroHasZeroSpeedOnAllAxes()
			{
				Velocity3D<double>.Zero.X.IsZero.ShouldBeTrue();
				Velocity3D<double>.Zero.Y.IsZero.ShouldBeTrue();
				Velocity3D<double>.Zero.Z.IsZero.ShouldBeTrue();
				Velocity3D<double>.Zero.IsZero.ShouldBeTrue();
				Velocity3D<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void ComputesSpeedMagnitude()
			{
				var velocity = Velocity.With
					(
						x: Speed.FromMetersPerSecond(3.0),
						y: Speed.FromMetersPerSecond(4.0),
						z: Speed.FromMetersPerSecond(0.0)
					);

				velocity.Speed.ShouldBe(Speed.FromMetersPerSecond(5.0));
			}

		[Fact]
		public static void AppliesVectorArithmetic()
			{
				var first = Velocity.With
					(
						x: Speed.FromMetersPerSecond(4.0),
						y: Speed.FromMetersPerSecond(6.0),
						z: Speed.FromMetersPerSecond(8.0)
					);
				var second = Velocity.With
					(
						x: Speed.FromMetersPerSecond(2.0),
						y: Speed.FromMetersPerSecond(3.0),
						z: Speed.FromMetersPerSecond(4.0)
					);

				(first + second).ShouldBe
					(
						Velocity.With
							(
								x: Speed.FromMetersPerSecond(6.0),
								y: Speed.FromMetersPerSecond(9.0),
								z: Speed.FromMetersPerSecond(12.0)
							)
					);
				(first - second).ShouldBe(second);
				(second * 2.0).ShouldBe(first);
				(second / 2.0).ShouldBe
					(
						Velocity.With
							(
								x: Speed.FromMetersPerSecond(1.0),
								y: Speed.FromMetersPerSecond(1.5),
								z: Speed.FromMetersPerSecond(2.0)
							)
					);
			}

		[Fact]
		public static void ConvertsOverDurationToPosition()
			{
				var velocity = Velocity.With
					(
						x: Speed.FromMetersPerSecond(1.0),
						y: Speed.FromMetersPerSecond(2.0),
						z: Speed.FromMetersPerSecond(3.0)
					);

				var position = velocity * TimeSpan.FromSeconds(2.0);

				position.ShouldBe
					(
						Position.At
							(
								x: Length.FromMeters(2.0),
								y: Length.FromMeters(4.0),
								z: Length.FromMeters(6.0)
							)
					);
			}

		[Fact]
		public static void StepsEachAxisSpeed()
			{
				var from = Velocity.With
					(
						x: Speed.FromMetersPerSecond(0.0),
						y: Speed.FromMetersPerSecond(0.0),
						z: Speed.FromMetersPerSecond(0.0)
					);
				var to = Velocity.With
					(
						x: Speed.FromMetersPerSecond(10.0),
						y: Speed.FromMetersPerSecond(10.0),
						z: Speed.FromMetersPerSecond(10.0)
					);
				var by = Velocity.With
					(
						x: Speed.FromMetersPerSecond(4.0),
						y: Speed.FromMetersPerSecond(4.0),
						z: Speed.FromMetersPerSecond(4.0)
					);

				from.SteppedTo(to, by).ShouldBe(by);
			}

		[Fact]
		public static void ConvertsSpeedsBetweenNumericTypes()
			{
				var converted = Velocity3D<double>.From
					(
						Velocity.With
							(
								x: Speed.FromMetersPerSecond(1f),
								y: Speed.FromMetersPerSecond(2f),
								z: Speed.FromMetersPerSecond(3f)
							)
					);

				converted.ShouldBe
					(
						Velocity.With
							(
								x: Speed.FromMetersPerSecond(1.0),
								y: Speed.FromMetersPerSecond(2.0),
								z: Speed.FromMetersPerSecond(3.0)
							)
					);
			}
	}