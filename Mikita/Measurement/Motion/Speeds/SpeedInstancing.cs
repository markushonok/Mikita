using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

public static class SpeedInstancing
	{
		extension<T>(Speed<T>)
			where T: struct, INumber<T>
			{
				public static Speed<T> Zero
					=> Speed.FromMetersPerSecond(T.Zero);
			}

		extension(Speed)
			{
				public static Speed<T> FromMetersPerSecond<T>
					(
						T number
					)
					where T: struct, INumber<T>
					=> new
						(
							MetersPerSecond: number
						);
			}
	}