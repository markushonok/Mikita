using Mikita.Measurement.Motion.Accelerations;
using Mikita.Measurement.Motion.Speeds;

namespace Mikita.Test.Measurement.Motion.Accelerations;

public static class AccelerationTest
	{
		[Fact]
		public static void ExposesItsReading()
			{
				var acceleration = Acceleration.FromMetersPerSecondSquared(2.5);
				acceleration.MetersPerSecondSquared.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = Acceleration.FromMetersPerSecondSquared(2.5);
				var right = Acceleration.FromMetersPerSecondSquared(2.5);
				var other = Acceleration.FromMetersPerSecondSquared(3.0);

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ZeroHasZeroReading()
			{
				Acceleration<double>.Zero.MetersPerSecondSquared.ShouldBe(0.0);
				Acceleration<double>.Zero.IsZero.ShouldBeTrue();
				Acceleration<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void ConvertsOverDurationToSpeed()
			{
				var acceleration = Acceleration.FromMetersPerSecondSquared(2.5);

				var speed = acceleration * TimeSpan.FromSeconds(4.0);

				speed.ShouldBe(Speed.FromMetersPerSecond(10.0));
			}

		[Fact]
		public static void AppliesScalarArithmetic()
			{
				var value = Acceleration.FromMetersPerSecondSquared(6.0);

				(value * 2.0).MetersPerSecondSquared.ShouldBe(12.0);
				(value / 2.0).MetersPerSecondSquared.ShouldBe(3.0);
				(-value).MetersPerSecondSquared.ShouldBe(-6.0);
			}

		[Fact]
		public static void ConvertsReadingBetweenNumericTypes()
			{
				var converted = Acceleration<double>.From
					(
						Acceleration.FromMetersPerSecondSquared(2.5f)
					);

				converted.ShouldBe
					(
						Acceleration.FromMetersPerSecondSquared(2.5)
					);
			}
	}