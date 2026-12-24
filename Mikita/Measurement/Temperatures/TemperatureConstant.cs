using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Defines reference temperatures on the Kelvin scale.
/// </summary>
public static class TemperatureConstant
	{
		extension<T>(Temperature<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// The freezing point of water at standard pressure: 273.15 K.
				/// </summary>
				public static Temperature<T> WaterFreezingPoint
					=> Temperature.FromKelvins(T.CreateChecked(273.15));
			}
	}