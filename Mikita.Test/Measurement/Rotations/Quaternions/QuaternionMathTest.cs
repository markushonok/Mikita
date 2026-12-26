using Mikita.Math.Vectors;
using Mikita.Measurement.Rotations.Quaternions;

namespace Mikita.Test.Measurement.Rotations.Quaternions;

public static class QuaternionMathTest
	{
		[Fact]
		public static void AddsAndSubtractsComponents()
			{
				var left = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);
				var right = Quaternion.With(w: 5.0, x: 6.0, y: 7.0, z: 8.0);

				(left + right).ShouldBe
					(
						Quaternion.With(w: 6.0, x: 8.0, y: 10.0, z: 12.0)
					);
				(left - right).ShouldBe
					(
						Quaternion.With(w: -4.0, x: -4.0, y: -4.0, z: -4.0)
					);
			}

		[Fact]
		public static void NegatesAndScalesComponents()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				(-value).ShouldBe
					(
						Quaternion.With(w: -1.0, x: -2.0, y: -3.0, z: -4.0)
					);
				(value * 2.0).ShouldBe
					(
						Quaternion.With(w: 2.0, x: 4.0, y: 6.0, z: 8.0)
					);
				(value / 2.0).ShouldBe
					(
						Quaternion.With(w: 0.5, x: 1.0, y: 1.5, z: 2.0)
					);
			}

		[Fact]
		public static void MultipliesByHamiltonProduct()
			{
				var left = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);
				var right = Quaternion.With(w: 5.0, x: 6.0, y: 7.0, z: 8.0);

				(left * right).ShouldBe
					(
						Quaternion.With
							(
								w: -60.0,
								x: 12.0,
								y: 30.0,
								z: 24.0
							)
					);
				(Quaternion<double>.Identity * left).ShouldBe(left);
				(left * Quaternion<double>.Identity).ShouldBe(left);
			}

		[Fact]
		public static void ComputesConjugateAndNorm()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				value.Conjugate.ShouldBe
					(
						Quaternion.With(w: 1.0, x: -2.0, y: -3.0, z: -4.0)
					);
				value.NormSquared.ShouldBe(30.0, tolerance: 1e-12);
				value.Norm.ShouldBe(System.Math.Sqrt(30.0), tolerance: 1e-12);
			}

		[Fact]
		public static void RotatesVectorByUnitQuaternion()
			{
				var halfTurn = System.Math.Sqrt(0.5);
				var rotation = Quaternion.With
					(
						w: halfTurn,
						x: 0.0,
						y: halfTurn,
						z: 0.0
					);
				var rotated = rotation.Rotate
					(
						Vector.PointingTo(x: 1.0, y: 0.0, z: 0.0)
					);

				rotated.X.ShouldBe(0.0, tolerance: 1e-12);
				rotated.Y.ShouldBe(0.0, tolerance: 1e-12);
				rotated.Z.ShouldBe(-1.0, tolerance: 1e-12);
			}

		[Fact]
		public static void ComputesInverseAndNormalized()
			{
				var value = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);
				var product = value * value.Inverse;
				var normalized = value.Normalized;

				product.W.ShouldBe(1.0, tolerance: 1e-12);
				product.X.ShouldBe(0.0, tolerance: 1e-12);
				product.Y.ShouldBe(0.0, tolerance: 1e-12);
				product.Z.ShouldBe(0.0, tolerance: 1e-12);
				normalized.Norm.ShouldBe(1.0, tolerance: 1e-12);
			}
	}