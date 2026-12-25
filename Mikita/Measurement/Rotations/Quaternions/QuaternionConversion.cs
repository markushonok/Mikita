using System.Numerics;

namespace Mikita.Measurement.Rotations.Quaternions;

/// <summary>
/// Converts quaternions between numeric types.
/// </summary>
public static class QuaternionConversion
	{
		extension<T>(Quaternion<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a quaternion whose components are the components of
				/// <paramref name="quaternion"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Quaternion<T> From<TSource>
					(
						Quaternion<TSource> quaternion
					)
					where TSource: struct, INumber<TSource>
					=> Quaternion.With
						(
							T.CreateChecked(quaternion.W),
							T.CreateChecked(quaternion.X),
							T.CreateChecked(quaternion.Y),
							T.CreateChecked(quaternion.Z)
						);
			}
	}