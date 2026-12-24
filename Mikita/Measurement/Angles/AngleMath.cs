using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// Provides arithmetic operations on the radian readings of angles.
/// </summary>
/// <remarks>
/// Operations apply numeric arithmetic directly to the radian readings.
/// Dividing one angle by another yields their dimensionless ratio.
/// </remarks>
public static class AngleMath
	{
		extension<T>(Angle)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Returns the angle with the lower radian reading.
				/// </summary>
				public static Angle<T> Min
					(
						Angle<T> left,
						Angle<T> right
					)
					=> left < right ? left : right;

				/// <summary>
				/// Returns the angle with the higher radian reading.
				/// </summary>
				public static Angle<T> Max
					(
						Angle<T> left,
						Angle<T> right
					)
					=> left > right ? left : right;
			}

		extension<T>(Angle<T>)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Adds two radian readings.
				/// </summary>
				public static Angle<T> operator +
					(
						Angle<T> augend,
						Angle<T> addend
					)
					=> Angle.FromRadians(augend.InRadians + addend.InRadians);

				/// <summary>
				/// Subtracts the second radian reading from the first.
				/// </summary>
				public static Angle<T> operator -
					(
						Angle<T> minuend,
						Angle<T> subtrahend
					)
					=> Angle.FromRadians(minuend.InRadians - subtrahend.InRadians);

				/// <summary>
				/// Reverses the sign of the radian reading.
				/// </summary>
				public static Angle<T> operator -
					(
						Angle<T> angle
					)
					=> Angle.FromRadians(-angle.InRadians);

				/// <summary>
				/// Scales the radian reading by the multiplier.
				/// </summary>
				public static Angle<T> operator *
					(
						Angle<T> multiplicand,
						T multiplier
					)
					=> Angle.FromRadians(multiplicand.InRadians * multiplier);

				/// <summary>
				/// Scales the radian reading by the divisor.
				/// </summary>
				public static Angle<T> operator /
					(
						Angle<T> dividend,
						T divisor
					)
					=> Angle.FromRadians(dividend.InRadians / divisor);

				/// <summary>
				/// Divides the first radian reading by the second, yielding a
				/// dimensionless ratio.
				/// </summary>
				public static T operator /
					(
						Angle<T> dividend,
						Angle<T> divisor
					)
					=> dividend.InRadians / divisor.InRadians;
			}

		extension<T>(Angle<T> angle)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Returns the angle with the absolute value of its radian
				/// reading.
				/// </summary>
				public Angle<T> Abs
					=> Angle.FromRadians(T.Abs(angle.InRadians));
			}
	}