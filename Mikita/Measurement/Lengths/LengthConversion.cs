using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// Converts lengths to numeric readings in other units.
/// </summary>
public static class LengthConversion
	{
		extension<T>(Length<T> length)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Returns the length in kilometers; one kilometer equals
				/// 1000 meters.
				/// </summary>
				public T Kilometers
					=> length.Meters / T.CreateChecked(1000);

				/// <summary>
				/// Returns the length in centimeters; one meter equals
				/// 100 centimeters.
				/// </summary>
				public T Centimeters
					=> length.Meters * T.CreateChecked(100);

				/// <summary>
				/// Returns the length in millimeters; one meter equals
				/// 1000 millimeters.
				/// </summary>
				public T Millimeters
					=> length.Meters * T.CreateChecked(1000);

				/// <summary>
				/// Returns the length in inches; one inch equals 0.0254 meters.
				/// </summary>
				public T Inches
					=> length.Meters * T.CreateChecked(10000)
						/ T.CreateChecked(254);
			}
	}