using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Converts temperatures to numeric readings on the Celsius and Fahrenheit
/// scales.
/// </summary>
public static class TemperatureConversion
	{
		extension<T>(Temperature<T> temperature)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Returns the temperature as a reading on the Celsius scale,
				/// where water freezes at 0 and boils at 100 at standard
				/// pressure.
				/// </summary>
				public T Celsius
					=> temperature.Kelvin - Temperature<T>.WaterFreezingPoint.Kelvin;

				/// <summary>
				/// Returns the temperature as a reading on the Fahrenheit scale,
				/// where water freezes at 32 and boils at 212 at standard
				/// pressure.
				/// </summary>
				public T Fahrenheit
					=> temperature.Celsius * T.CreateChecked(1.8)
						+ T.CreateChecked(32);
			}
	}