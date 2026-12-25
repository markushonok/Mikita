using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// Converts lengths to readings in other units and between numeric types.
/// </summary>
public static class LengthConversion
	{
		extension<T>(Length<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a length whose meter reading is the reading of
				/// <paramref name="length"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Length<T> From<TSource>
					(
						Length<TSource> length
					)
					where TSource: struct, INumber<TSource>
					=> Length.FromMeters
						(
							T.CreateChecked(length.Meters)
						);
			}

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