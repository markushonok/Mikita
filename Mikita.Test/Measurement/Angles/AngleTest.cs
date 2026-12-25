using Mikita.Measurement.Angles;

namespace Mikita.Test.Measurement.Angles;

public static class AngleTest
	{
		[Fact]
		public static void ExposesItsRadianReading()
			{
				var angle = 1.5.rad;
				angle.InRadians.ShouldBe(1.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = 1.5.rad;
				var right = 1.5.rad;
				var other = 2.0.rad;

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ConvertsReadingsBetweenUnits()
			{
				var full = 180.0;
				var quarter = 0.25;
				var pi = System.Math.PI;
				var halfPi = pi / 2.0;

				Angle.FromDegrees(full).InRadians
					.ShouldBe(pi, tolerance: 1e-12);
				Angle.FromTurns(quarter).InRadians
					.ShouldBe(halfPi, tolerance: 1e-12);
				Angle.FromRadians(pi).Degrees
					.ShouldBe(full, tolerance: 1e-12);
				Angle.FromRadians(halfPi).Turns
					.ShouldBe(quarter, tolerance: 1e-12);
			}

		[Fact]
		public static void LiteralsUseTheirDeclaredUnit()
			{
				var radians = 1.5.rad;
				var degrees = 90.0.deg;
				var turns = 0.5.turns;

				radians.InRadians.ShouldBe(1.5);
				degrees.Degrees.ShouldBe(90.0, tolerance: 1e-12);
				turns.Turns.ShouldBe(0.5, tolerance: 1e-12);
			}

		[Fact]
		public static void ZeroHasZeroReading()
			{
				Angle<double>.Zero.InRadians.ShouldBe(0.0);
				Angle<double>.Zero.IsZero.ShouldBeTrue();
				Angle<double>.Zero.IsNotZero.ShouldBeFalse();
			}

		[Fact]
		public static void AppliesArithmeticToRadianReadings()
			{
				var first = 5.0.rad;
				var second = 2.0.rad;

				(first + second).InRadians.ShouldBe(7.0);
				(first - second).InRadians.ShouldBe(3.0);
				(-first).InRadians.ShouldBe(-5.0);
				(first * 2.0).InRadians.ShouldBe(10.0);
				(first / 2.0).InRadians.ShouldBe(2.5);
				(first / second).ShouldBe(2.5);
				(-first).Abs.ShouldBe(first);
			}

		[Fact]
		public static void SelectsLowerAndHigherReadings()
			{
				var lower = 1.0.rad;
				var higher = 2.0.rad;

				Angle.Min(lower, higher).ShouldBe(lower);
				Angle.Max(lower, higher).ShouldBe(higher);
			}

		[Fact]
		public static void StepsTowardTargetByIncrement()
			{
				var start = 0.0.deg;
				var target = 10.0.deg;
				var by = 4.0.deg;

				var stepped = start.SteppedTo(target, by);

				stepped.Degrees.ShouldBe(4.0, tolerance: 1e-12);
			}

		[Fact]
		public static void ConvertsRadianReadingBetweenNumericTypes()
			{
				var converted = Angle<double>.From(1.5f.rad);

				converted.ShouldBe(1.5.rad);
			}
	}