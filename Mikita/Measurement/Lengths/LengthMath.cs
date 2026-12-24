using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// Provides arithmetic operations over the meter readings of lengths.
/// </summary>
/// <remarks>
/// Operations apply numeric arithmetic directly to the meter readings.
/// Dividing one length by another yields their dimensionless ratio.
/// </remarks>
public static class LengthMath
	{
		extension<T>(Length<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds two meter readings.
				/// </summary>
				public static Length<T> operator +
					(
						Length<T> augend,
						Length<T> addend
					)
					=> new(augend.Meters + addend.Meters);

				/// <summary>
				/// Subtracts the second meter reading from the first.
				/// </summary>
				public static Length<T> operator -
					(
						Length<T> minuend,
						Length<T> subtrahend
					)
					=> new(minuend.Meters - subtrahend.Meters);

				/// <summary>
				/// Reverses the sign of the meter reading.
				/// </summary>
				public static Length<T> operator -
					(
						Length<T> length
					)
					=> new(-length.Meters);

				/// <summary>
				/// Scales the meter reading by the multiplier.
				/// </summary>
				public static Length<T> operator *
					(
						Length<T> length,
						T multiplier
					)
					=> new(length.Meters * multiplier);

				/// <summary>
				/// Scales the meter reading by the divisor.
				/// </summary>
				public static Length<T> operator /
					(
						Length<T> length,
						T divisor
					)
					=> new(length.Meters / divisor);

				/// <summary>
				/// Divides the first meter reading by the second, yielding a
				/// dimensionless ratio.
				/// </summary>
				public static T operator /
					(
						Length<T> dividend,
						Length<T> divisor
					)
					=> dividend.Meters / divisor.Meters;
			}
	}