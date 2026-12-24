using Mikita.Measurement.Motion.Speeds;
using System;
using System.Numerics;

namespace Mikita.Measurement.Motion.Accelerations;

public static class AccelerationArithmetic
	{
		extension<T>(Acceleration<T>)
			where T: struct, INumber<T>
			{
				public static Speed<T> operator *
					(
						Acceleration<T> multiplicand,
						TimeSpan multiplier
					)
					=> Speed.FromMetersPerSecond
						(
							multiplicand.MetersPerSecondSquared
								* T.CreateChecked(multiplier.TotalSeconds)
						);

				public static Acceleration<T> operator *
					(
						Acceleration<T> multiplicand,
						T multiplier
					)
					=> Acceleration.FromMetersPerSecondSquared
						(
							multiplicand.MetersPerSecondSquared
								* multiplier
						);

				public static Acceleration<T> operator -
					(
						Acceleration<T> acceleration
					)
					=> Acceleration.FromMetersPerSecondSquared
						(
							-acceleration.MetersPerSecondSquared
						);

				public static Acceleration<T> operator /
					(
						Acceleration<T> dividend,
						T divisor
					)
					=> Acceleration.FromMetersPerSecondSquared
						(
							dividend.MetersPerSecondSquared / divisor
						);
			}
	}