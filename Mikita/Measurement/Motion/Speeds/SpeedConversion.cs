using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

/// <summary>
/// Converts speeds between numeric types.
/// </summary>
public static class SpeedConversion
	{
		extension<T>(Speed<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a speed whose meter-per-second reading is the reading
				/// of <paramref name="speed"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Speed<T> From<TSource>
					(
						Speed<TSource> speed
					)
					where TSource: struct, INumber<TSource>
					=> Speed.FromMetersPerSecond
						(
							T.CreateChecked(speed.MetersPerSecond)
						);
			}
	}