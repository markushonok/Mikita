using Mikita.Measurement.Lengths;
using Mikita.Measurement.Motion.Speeds;

namespace Mikita.Test.Measurement.Motion.Speeds;

public static class SpeedTest
	{
		[Fact]
		public static void ExposesItsMeterPerSecondReading()
			{
				var speed = Speed.FromMetersPerSecond(2.5);
				speed.MetersPerSecond.ShouldBe(2.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = Speed.FromMetersPerSecond(2.5);
				var right = Speed.FromMetersPerSecond(2.5);
				var other = Speed.FromMetersPerSecond(3.0);

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ZeroHasZeroReading()
			{
				Speed<double>.Zero.MetersPerSecond.ShouldBe(0.0);
				Speed<double>.Zero.IsZero.ShouldBeTrue();
				Speed<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void AppliesArithmeticToMeterPerSecondReadings()
			{
				var first = Speed.FromMetersPerSecond(5.0);
				var second = Speed.FromMetersPerSecond(2.0);

				(first + second).MetersPerSecond.ShouldBe(7.0);
				(first - second).MetersPerSecond.ShouldBe(3.0);
				(first * 2.0).MetersPerSecond.ShouldBe(10.0);
				(first / 2.0).MetersPerSecond.ShouldBe(2.5);
			}

		[Fact]
		public static void ConvertsOverDurationToLength()
			{
				var speed = Speed.FromMetersPerSecond(2.5);

				var length = speed * TimeSpan.FromSeconds(4.0);

				length.ShouldBe(Length.FromMeters(10.0));
			}

		[Fact]
		public static void StepsTowardTarget()
			{
				var start = Speed.FromMetersPerSecond(0.0);
				var target = Speed.FromMetersPerSecond(10.0);
				var by = Speed.FromMetersPerSecond(4.0);

				start.StepTo(target, by)
					.ShouldBe(Speed.FromMetersPerSecond(4.0));
			}

		[Fact]
		public static void ConvertsReadingBetweenNumericTypes()
			{
				Speed<double>
					.From(Speed.FromMetersPerSecond(2.5f))
					.ShouldBe(Speed.FromMetersPerSecond(2.5));
			}
	}