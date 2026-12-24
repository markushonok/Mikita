using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// Creates lengths from readings in common units.
/// </summary>
public static class LengthInstancing
	{
		extension<T>(Length)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Stores the numeric reading as a length in meters.
				/// </summary>
				public static Length<T> FromMeters
					(
						T number
					)
					=> new(number);

				/// <summary>
				/// Converts a kilometer reading to meters.
				/// </summary>
				public static Length<T> FromKilometers
					(
						T number
					)
					=> new(number * T.CreateChecked(1000));

				/// <summary>
				/// Converts a centimeter reading to meters.
				/// </summary>
				public static Length<T> FromCentimeters
					(
						T number
					)
					=> new(number / T.CreateChecked(100));

				/// <summary>
				/// Converts a millimeter reading to meters.
				/// </summary>
				public static Length<T> FromMillimeters
					(
						T number
					)
					=> new(number / T.CreateChecked(1000));

				/// <summary>
				/// Converts an inch reading to meters; one inch equals
				/// 0.0254 meters.
				/// </summary>
				public static Length<T> FromInches
					(
						T number
					)
					=> new
						(
							number * T.CreateChecked(254)
								/ T.CreateChecked(10000)
						);
			}

		extension<T>(Length<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// A length whose meter reading is zero.
				/// </summary>
				public static Length<T> Zero
					=> new(T.Zero);
			}
	}