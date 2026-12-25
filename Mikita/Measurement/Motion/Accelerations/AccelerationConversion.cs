using System.Numerics;

namespace Mikita.Measurement.Motion.Accelerations;

/// <summary>
/// Converts accelerations between numeric types.
/// </summary>
public static class AccelerationConversion
	{
		extension<T>(Acceleration<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates an acceleration whose meter-per-second-squared reading
				/// is the reading of <paramref name="acceleration"/> converted
				/// to <typeparamref name="T"/>.
				/// </summary>
				public static Acceleration<T> From<TSource>
					(
						Acceleration<TSource> acceleration
					)
					where TSource: struct, INumber<TSource>
					=> Acceleration.FromMetersPerSecondSquared
						(
							T.CreateChecked
								(
									acceleration.MetersPerSecondSquared
								)
						);
			}
	}