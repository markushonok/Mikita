using Mikita.Measurement.Rotations.Quaternions;
using System.Globalization;

namespace Mikita.Test.Measurement.Rotations.Quaternions;

public static class QuaternionTest
	{
		[Fact]
		public static void CreatesQuaternionWithComponents()
			{
				var quaternion = Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0);

				quaternion.ShouldBe(Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0));
				quaternion.W.ShouldBe(1.0);
				quaternion.X.ShouldBe(2.0);
				quaternion.Y.ShouldBe(3.0);
				quaternion.Z.ShouldBe(4.0);
			}

		[Fact]
		public static void IdentityHasUnitScalarAndZeroVector()
			{
				Quaternion<double>.Identity
					.ShouldBe(Quaternion.With(w: 1.0, x: 0.0, y: 0.0, z: 0.0));
			}

		[Fact]
		public static void FormatsComponentsInOrder()
			{
				Quaternion.With(w: 1, x: 2, y: 3, z: 4)
					.ToString(CultureInfo.InvariantCulture)
					.ShouldBe("(1, 2, 3, 4)");
			}

		[Fact]
		public static void CanonicalOrientationHasPositiveFirstComponent()
			{
				var opposite = Quaternion.With
					(
						w: 0.0,
						x: 0.0,
						y: -1.0,
						z: 0.0
					);

				opposite.IsCanonical.ShouldBeFalse();
				opposite.Canonical.ShouldBe
					(
						Quaternion.With
							(
								w: 0.0,
								x: 0.0,
								y: 1.0,
								z: 0.0
							)
					);
				(-Quaternion<double>.Identity).Canonical
					.ShouldBe(Quaternion<double>.Identity);
				Quaternion<double>.Zero.IsCanonical.ShouldBeFalse();
			}

		[Fact]
		public static void ConvertsComponentsBetweenNumericTypes()
			{
				var converted = Quaternion<double>.From
					(
						Quaternion.With(w: 1f, x: 2f, y: 3f, z: 4f)
					);

				converted.ShouldBe
					(
						Quaternion.With(w: 1.0, x: 2.0, y: 3.0, z: 4.0)
					);
			}
	}