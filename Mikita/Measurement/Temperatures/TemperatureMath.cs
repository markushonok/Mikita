using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Provides arithmetic operations on the Kelvin readings of temperatures.
/// </summary>
/// <remarks>
/// Operations apply the numeric arithmetic of the temperature's scalar type
/// directly to the Kelvin readings; they do not model a separate
/// temperature-difference quantity.
/// </remarks>
public static class TemperatureMath
	{
		extension<T>(Temperature<T> temperature)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Returns the temperature with the absolute value of its Kelvin
				/// reading.
				/// </summary>
				public Temperature<T> MathAbs
					=> new(T.Abs(temperature.Kelvin));
			}

		extension<T>(Temperature<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds the Kelvin readings of two temperatures.
				/// </summary>
				public static Temperature<T> operator +
					(
						Temperature<T> augend,
						Temperature<T> addend
					)
					=> new(augend.Kelvin + addend.Kelvin);

				/// <summary>
				/// Subtracts the Kelvin reading of the second temperature from
				/// the first.
				/// </summary>
				public static Temperature<T> operator -
					(
						Temperature<T> minuend,
						Temperature<T> subtrahend
					)
					=> new(minuend.Kelvin - subtrahend.Kelvin);

				/// <summary>
				/// Scales the Kelvin reading by the multiplier.
				/// </summary>
				public static Temperature<T> operator *
					(
						Temperature<T> multiplicand,
						T multiplier
					)
					=> Temperature.FromKelvins(multiplicand.Kelvin * multiplier);

				/// <summary>
				/// Divides the Kelvin reading by the divisor.
				/// </summary>
				public static Temperature<T> operator /
					(
						Temperature<T> dividend,
						T divisor
					)
					=> Temperature.FromKelvins(dividend.Kelvin / divisor);
			}
	}