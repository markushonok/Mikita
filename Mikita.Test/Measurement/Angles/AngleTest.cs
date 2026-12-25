using Mikita.Measurement.Angles;

namespace Mikita.Test.Measurement.Angles;

public static class AngleTest
	{
		[Fact]
		public static void ExposesItsRadianReading()
			{
				var angle = Angle.FromRadians(1.5);
				angle.InRadians.ShouldBe(1.5);
			}

		[Fact]
		public static void EqualReadingsAreEqual()
			{
				var left = Angle.FromRadians(1.5);
				var right = Angle.FromRadians(1.5);
				var other = Angle.FromRadians(2.0);

				left.ShouldBe(right);
				(left == right).ShouldBeTrue();
				(left != other).ShouldBeTrue();
				left.GetHashCode().ShouldBe(right.GetHashCode());
			}

		[Fact]
		public static void ConvertsReadingsBetweenUnits()
			{
				Angle.FromDegrees(180.0).InRadians
					.ShouldBe(System.Math.PI, tolerance: 1e-12);
				Angle.FromTurns(0.25).InRadians
					.ShouldBe(System.Math.PI / 2.0, tolerance: 1e-12);
				Angle.FromRadians(System.Math.PI).Degrees
					.ShouldBe(180.0, tolerance: 1e-12);
				Angle.FromRadians(System.Math.PI / 2.0).Turns
					.ShouldBe(0.25, tolerance: 1e-12);
			}

		[Fact]
		public static void LiteralsUseTheirDeclaredUnit()
			{
				var radians = 1.5.rad;
				var degrees = 90.0.deg;
				var turns = 0.5.turns;

				radians.ShouldBe(Angle.FromRadians(1.5));
				degrees.ShouldBe(Angle.FromDegrees(90.0));
				turns.ShouldBe(Angle.FromTurns(0.5));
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
				var first = Angle.FromRadians(5.0);
				var second = Angle.FromRadians(2.0);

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
				var lower = Angle.FromRadians(1.0);
				var higher = Angle.FromRadians(2.0);

				Angle.Min(lower, higher).ShouldBe(lower);
				Angle.Max(lower, higher).ShouldBe(higher);
			}

		[Fact]
		public static void StepsTowardTargetByIncrement()
			{
				var start = Angle.FromDegrees(0.0);
				var target = Angle.FromDegrees(10.0);
				var by = Angle.FromDegrees(4.0);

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