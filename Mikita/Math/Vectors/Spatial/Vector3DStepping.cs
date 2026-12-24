using Mikita.Math.Numbers;
using System.Numerics;

namespace Mikita.Math.Vectors.Spatial;

public static class Vector3DStepping
	{
		public static Vector3D<T> NormalStepTo<T>
			(
				this Vector3D<T> from,
				Vector3D<T> to,
				T by
			)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				var local = to - from;
				var length = local.Length;
				if (length == T.Zero) return to;
				var normal = local / length;
				return from.StepTo(to, normal * by);
			}

		public static Vector3D<T> StepTo<T>
			(
				this Vector3D<T> from,
				Vector3D<T> to,
				Vector3D<T> by
			)
			where T: struct, INumber<T>
			=> new
				(
					from.X.Stepped(to.X, by.X),
					from.Y.Stepped(to.Y, by.Y),
					from.Z.Stepped(to.Z, by.Z)
				);
	}