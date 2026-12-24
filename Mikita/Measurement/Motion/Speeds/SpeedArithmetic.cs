using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Lengths;
using Mikita.Measurement.Motion.Velocities2D;
using Mikita.Measurement.Motion.Velocities3D;
using System;
using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

public static class SpeedArithmetic
	{
		extension<T>(Speed<T>)
			where T: struct, INumber<T>
			{
				public static Speed<T> operator +
					(
						Speed<T> augend,
						Speed<T> addend
					)
					=> Speed.FromMetersPerSecond
						(
							augend.MetersPerSecond
							+ addend.MetersPerSecond
						);

				public static Speed<T> operator -
					(
						Speed<T> minuend,
						Speed<T> subtrahend
					)
					=> Speed.FromMetersPerSecond
						(
							minuend.MetersPerSecond
							- subtrahend.MetersPerSecond
						);

				public static Velocity3D<T> operator *
					(
						Speed<T> multiplicand,
						Vector3D<T> multiplier
					)
					=> Velocity.Of
						(
							multiplicand * multiplier.X,
							multiplicand * multiplier.Y,
							multiplicand * multiplier.Z
						);

				public static Speed<T> operator *
					(
						Speed<T> multiplicand,
						T multiplier
					)
					=> Speed.FromMetersPerSecond
						(
							multiplicand.MetersPerSecond
							* multiplier
						);

				public static Length<T> operator *
					(
						Speed<T> speed,
						TimeSpan time
					)
					=> Length.FromMeters
						(
							speed.MetersPerSecond
							* T.CreateChecked(time.TotalSeconds)
						);

				public static Speed<T> operator /
					(
						Speed<T> dividend,
						T divisor
					)
					=> Speed.FromMetersPerSecond
						(
							dividend.MetersPerSecond
							/ divisor
						);
			}
	}