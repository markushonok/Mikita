using Mikita.Math.Aabbs;
using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Angles;
using Mikita.Measurement.Rotations;
using Mikita.Measurement.Rotations.Quaternions;

namespace Mikita.Test.Measurement.Rotations;

public static class RotationMatrixTest
	{
		[Fact]
		public static void IdentityHasUnitAxes()
			{
				var identity = RotationMatrix<double>.Identity;

				identity.XAxis.ShouldBe
					(
						Vector.PointingTo(x: 1.0, y: 0.0, z: 0.0)
					);
				identity.YAxis.ShouldBe
					(
						Vector.PointingTo(x: 0.0, y: 1.0, z: 0.0)
					);
				identity.ZAxis.ShouldBe
					(
						Vector.PointingTo(x: 0.0, y: 0.0, z: 1.0)
					);
			}

		[Fact]
		public static void NormalizesQuaternionBeforeConversion()
			{
				var quaternion = Quaternion.With
					(
						w: 1.0,
						x: 0.0,
						y: 1.0,
						z: 0.0
					);
				var matrix = RotationMatrix<double>.From(quaternion);

				AssertVector
					(
						matrix.Rotate
							(
								Vector.PointingTo
									(
										x: 1.0,
										y: 0.0,
										z: 0.0
									)
							),
						x: 0.0,
						y: 0.0,
						z: -1.0
					);
			}

		[Fact]
		public static void AppliesPitchYawAndRollInYxzOrder()
			{
				var quaternion = Rotation.Of
					(
						x: 90f.deg,
						y: 90f.deg,
						z: 0f.deg
					)
					.ToQuaternionYxz();
				var matrix = RotationMatrix<double>.From
					(
						Quaternion<double>.From(quaternion)
					);

				AssertVector
					(
						matrix.Rotate
							(
								Vector.PointingTo
									(
										x: 0.0,
										y: 0.0,
										z: 1.0
									)
							),
						x: 0.0,
						y: -1.0,
						z: 0.0
					);
				AssertVector
					(
						matrix.InverseRotate
							(
								Vector.PointingTo
									(
										x: 0.0,
										y: -1.0,
										z: 0.0
									)
							),
						x: 0.0,
						y: 0.0,
						z: 1.0
					);
			}

		[Fact]
		public static void QuaternionAndMatrixRotateVectorsAlike()
			{
				var parent = Rotation.Of
					(
						x: 0.0.deg,
						y: 90.0.deg,
						z: 0.0.deg
					)
					.ToQuaternionYxz();
				var child = Rotation.Of
					(
						x: 0.0.deg,
						y: (-45.0).deg,
						z: 0.0.deg
					)
					.ToQuaternionYxz();
				var input = Vector.PointingTo
					(
						x: 1.0,
						y: 0.0,
						z: 0.0
					);
				var combined = (parent * child).Normalized;
				var byQuaternion = combined.Rotate(input);
				var byMatrix = RotationMatrix<double>
					.From(combined)
					.Rotate(input);

				AssertVector
					(
						byQuaternion,
						x: System.Math.Sqrt(0.5),
						y: 0.0,
						z: -System.Math.Sqrt(0.5)
					);
				AssertVector
					(
						byMatrix,
						x: System.Math.Sqrt(0.5),
						y: 0.0,
						z: -System.Math.Sqrt(0.5)
					);
			}

		[Fact]
		public static void TransformsBoundsConservatively()
			{
				var quaternion = Rotation.Of
					(
						x: 0f.deg,
						y: 90f.deg,
						z: 0f.deg
					)
					.ToQuaternionYxz();
				var matrix = RotationMatrix<double>.From
					(
						RotationMatrix<float>.From(quaternion)
					);
				var bounds = Aabb.With
					(
						min: Vector.PointingTo(x: -2.0, y: -3.0, z: -4.0),
						max: Vector.PointingTo(x: 2.0, y: 3.0, z: 4.0)
					);

				var transformed = matrix.Transform(bounds);

				AssertVector
					(
						transformed.Min,
						x: -4.0,
						y: -3.0,
						z: -2.0
					);
				AssertVector
					(
						transformed.Max,
						x: 4.0,
						y: 3.0,
						z: 2.0
					);
			}

		private static void AssertVector
			(
				Vector3D<double> actual,
				double x,
				double y,
				double z
			)
			{
				actual.X.ShouldBe(x, tolerance: 0.000001);
				actual.Y.ShouldBe(y, tolerance: 0.000001);
				actual.Z.ShouldBe(z, tolerance: 0.000001);
			}

		[Fact]
		public static void ConvertsAxesBetweenNumericTypes()
			{
				var single = RotationMatrix<float>.Identity;
				var converted = RotationMatrix<double>.From(single);

				converted.XAxis.ShouldBe
					(
						Vector.PointingTo(x: 1.0, y: 0.0, z: 0.0)
					);
				converted.YAxis.ShouldBe
					(
						Vector.PointingTo(x: 0.0, y: 1.0, z: 0.0)
					);
				converted.ZAxis.ShouldBe
					(
						Vector.PointingTo(x: 0.0, y: 0.0, z: 1.0)
					);
			}
	}