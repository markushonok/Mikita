using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Angles;
using Mikita.Structs.Referring;
using System.Numerics;

namespace Mikita.Measurement.Rotations.EulerAngles;

public static class EulerAngleStepping
	{
		public static void NormalStepTo<T>
			(
				this IRef<EulerAngle<T>> current,
				EulerAngle<T> target,
				Angle<T> by
			)
			where T:
				struct,
				INumber<T>,
				IFloatingPointConstants<T>,
				IRootFunctions<T>
			=> current.Value = current.Value.NormalSteppedTo(target, by);

		public static EulerAngle<T> NormalSteppedTo<T>
			(
				this EulerAngle<T> from,
				EulerAngle<T> to,
				Angle<T> by
			)
			where T:
				struct,
				INumber<T>,
				IFloatingPointConstants<T>,
				IRootFunctions<T>
			{
				var local = to - from;
				var length = local.ToRadianVector().Length;
				if (length == T.Zero) return to;
				var normal = local / length;
				return from.SteppedTo(to, normal * by.InRadians);
			}

		public static EulerAngle<T> SteppedTo<T>
			(
				this EulerAngle<T> from,
				EulerAngle<T> to,
				EulerAngle<T> by
			)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			=> Rotation.Of
				(
					from.X.SteppedTo(to.X, by.X),
					from.Y.SteppedTo(to.Y, by.Y),
					from.Z.SteppedTo(to.Z, by.Z)
				);
	}