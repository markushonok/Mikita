using Mikita.Math.Numbers;
using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

public static class SpeedStepping
	{
		extension<T>(Speed<T> from)
			where T: struct, INumber<T>
			{
				public Speed<T> StepTo
					(
						Speed<T> to,
						Speed<T> by
					)
					=> Speed.FromMetersPerSecond
						(
							from.MetersPerSecond.Stepped
								(
									to.MetersPerSecond,
									by.MetersPerSecond
								)
						);
			}
	}