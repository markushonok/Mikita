using System.Numerics;

namespace Mikita.Measurement.Motion.Accelerations;

public static class AccelerationInstancing
	{
		extension<T>(Acceleration<T>)
			where T: struct, INumber<T>
			{
				public static Acceleration<T> Zero
					=> Acceleration.FromMetersPerSecondSquared(T.Zero);
			}

		extension(Acceleration)
			{
				public static Acceleration<T> FromMetersPerSecondSquared<T>
					(
						T number
					)
					where T: struct, INumber<T>
					=> new
						(
							MetersPerSecondSquared: number
						);
			}
	}