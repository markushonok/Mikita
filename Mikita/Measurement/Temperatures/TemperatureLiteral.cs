using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Creates temperatures from numeric literals using K, C, or F suffixes.
/// </summary>
public static class TemperatureLiteral
	{
		extension<T>(T number)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a temperature whose absolute Kelvin reading is the
				/// number.
				/// </summary>
				/// <remarks>
				/// No scale conversion is applied.
				/// </remarks>
				public Temperature<T> K
					=> new(Kelvin: number);

				/// <summary>
				/// Creates a temperature from the number interpreted as a
				/// Celsius reading.
				/// </summary>
				/// <remarks>
				/// Converts the reading to the absolute Kelvin scale.
				/// </remarks>
				public Temperature<T> C
					=> Temperature.FromCelsius(number);

				/// <summary>
				/// Creates a temperature from the number interpreted as a
				/// Fahrenheit reading.
				/// </summary>
				/// <remarks>
				/// Converts the reading to the absolute Kelvin scale.
				/// </remarks>
				public Temperature<T> F
					=> Temperature.FromFahrenheit(number);
			}
	}