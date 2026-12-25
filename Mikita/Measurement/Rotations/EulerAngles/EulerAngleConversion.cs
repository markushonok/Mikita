using Mikita.Measurement.Angles;
using Mikita.Measurement.Rotations;
using System.Numerics;

namespace Mikita.Measurement.Rotations.EulerAngles;

/// <summary>
/// Converts Euler angles between numeric types.
/// </summary>
public static class EulerAngleConversion
	{
		extension<T>(EulerAngle<T>)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Creates a rotation whose axis angles are the axis angles of
				/// <paramref name="rotation"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static EulerAngle<T> From<TSource>
					(
						EulerAngle<TSource> rotation
					)
					where TSource:
						struct,
						INumber<TSource>,
						IFloatingPointConstants<TSource>
					=> Rotation.Of
						(
							Angle<T>.From(rotation.X),
							Angle<T>.From(rotation.Y),
							Angle<T>.From(rotation.Z)
						);
			}
	}