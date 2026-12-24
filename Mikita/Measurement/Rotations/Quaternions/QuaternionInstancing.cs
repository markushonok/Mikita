using System.Numerics;

namespace Mikita.Measurement.Rotations.Quaternions;

public static class QuaternionInstancing
	{
		extension<T>(Quaternion)
			where T: struct
			{
				/// <summary>
				/// Creates a quaternion with the specified scalar and imaginary
				/// components.
				/// </summary>
				public static Quaternion<T> With(T w, T x, T y, T z)
					=> new(w, x, y, z);
			}

		extension<T>(Quaternion<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// A quaternion with all four components equal to zero.
				/// </summary>
				public static Quaternion<T> Zero
					=> new
						(
							W: T.Zero,
							X: T.Zero,
							Y: T.Zero,
							Z: T.Zero
						);

				/// <summary>
				/// The identity quaternion, representing no rotation: W is one
				/// and X, Y, and Z are zero.
				/// </summary>
				public static Quaternion<T> Identity
					=> new
						(
							W: T.One,
							X: T.Zero,
							Y: T.Zero,
							Z: T.Zero
						);
			}
	}