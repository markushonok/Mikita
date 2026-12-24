using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Positions;
using System;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public static class Velocity3DArithmetic
	{
		extension<T>(Velocity3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds two velocities component-wise.
				/// </summary>
				public static Velocity3D<T> operator +
					(
						Velocity3D<T> augend,
						Velocity3D<T> addend
					)
					=> new
						(
							augend.X + addend.X,
							augend.Y + addend.Y,
							augend.Z + addend.Z
						);

				/// <summary>
				/// Subtracts the second velocity from the first component-wise.
				/// </summary>
				public static Velocity3D<T> operator -
					(
						Velocity3D<T> minuend,
						Velocity3D<T> subtrahend
					)
					=> new
						(
							minuend.X - subtrahend.X,
							minuend.Y - subtrahend.Y,
							minuend.Z - subtrahend.Z
						);

				/// <summary>
				/// Scales every axis speed by the multiplier.
				/// </summary>
				public static Velocity3D<T> operator *
					(
						Velocity3D<T> multiplicand,
						T multiplier
					)
					=> Velocity.With
						(
							multiplicand.X * multiplier,
							multiplicand.Y * multiplier,
							multiplicand.Z * multiplier
						);

				/// <summary>
				/// Converts a velocity over the specified duration into a
				/// position.
				/// </summary>
				public static Position3D<T> operator *
					(
						Velocity3D<T> velocity,
						TimeSpan duration
					)
					=> Position.At
						(
							velocity.X * duration,
							velocity.Y * duration,
							velocity.Z * duration
						);

				/// <summary>
				/// Divides every axis speed by the divisor.
				/// </summary>
				public static Velocity3D<T> operator /
					(
						Velocity3D<T> dividend,
						T divisor
					)
					=> Velocity.With
						(
							dividend.X / divisor,
							dividend.Y / divisor,
							dividend.Z / divisor
						);
			}
	}