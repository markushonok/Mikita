using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Creates temperatures from numeric readings on common temperature scales.
/// </summary>
public static class TemperatureInstancing
	{
		extension<T>(Temperature)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a temperature from a reading already expressed in
				/// kelvins.
				/// </summary>
				public static Temperature<T> FromKelvins
					(
						T number
					)
					=> new(number);

				/// <summary>
				/// Creates a temperature from a Celsius reading, converting it
				/// to the absolute Kelvin scale.
				/// </summary>
				public static Temperature<T> FromCelsius
					(
						T number
					)
					=> new(number + Temperature<T>.WaterFreezingPoint.Kelvin);

				/// <summary>
				/// Creates a temperature from a Fahrenheit reading, converting it
				/// to the absolute Kelvin scale.
				/// </summary>
				public static Temperature<T> FromFahrenheit
					(
						T number
					)
					{
						var thirtyTwo = T.CreateChecked(32);
						var fiveNinths = T.CreateChecked(5.0 / 9.0);
						var kelvins = (number - thirtyTwo) * fiveNinths
							+ Temperature<T>.WaterFreezingPoint.Kelvin;
						return Temperature.FromKelvins(kelvins);
					}
			}
	}