using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Converts temperatures to readings on other scales and between numeric
/// types.
/// </summary>
public static class TemperatureConversion
	{
		extension<T>(Temperature<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a temperature whose Kelvin reading is the reading of
				/// <paramref name="temperature"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Temperature<T> From<TSource>
					(
						Temperature<TSource> temperature
					)
					where TSource: struct, INumber<TSource>
					=> Temperature.FromKelvins
						(
							T.CreateChecked(temperature.Kelvin)
						);
			}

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