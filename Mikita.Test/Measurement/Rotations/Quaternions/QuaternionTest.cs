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
	}