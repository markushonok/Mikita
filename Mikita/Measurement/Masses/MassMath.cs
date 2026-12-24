using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// Provides arithmetic operations over the kilogram readings of masses.
/// </summary>
/// <remarks>
/// Operations apply numeric arithmetic directly to the kilogram readings
/// without unit conversion.
/// </remarks>
public static class MassMath
	{
		extension<T>(Mass<T>)
			where T: struct, INumber<T>
			{
				/// <summary>Adds two kilogram readings.</summary>
				public static Mass<T> operator +
					(
						Mass<T> augend,
						Mass<T> addend
					)
					=> new(augend.Kilograms + addend.Kilograms);

				/// <summary>
				/// Subtracts the second kilogram reading from the first.
				/// </summary>
				public static Mass<T> operator -
					(
						Mass<T> minuend,
						Mass<T> subtrahend
					)
					=> new(minuend.Kilograms - subtrahend.Kilograms);

				/// <summary>Scales the kilogram reading by the multiplier.</summary>
				public static Mass<T> operator *
					(
						Mass<T> mass,
						T multiplier
					)
					=> new(mass.Kilograms * multiplier);

				/// <summary>Scales the kilogram reading by the divisor.</summary>
				public static Mass<T> operator /
					(
						Mass<T> mass,
						T divisor
					)
					=> new(mass.Kilograms / divisor);
			}
	}