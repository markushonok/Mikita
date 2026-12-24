using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// Creates masses from readings in metric units.
/// </summary>
public static class MassInstancing
	{
		extension<T>(Mass)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Stores the numeric reading as a mass in kilograms.
				/// </summary>
				public static Mass<T> FromKilograms
					(
						T number
					)
					=> new(number);

				/// <summary>
				/// Converts a gram reading to kilograms.
				/// </summary>
				public static Mass<T> FromGrams
					(
						T number
					)
					=> new(number / T.CreateChecked(1000));

				/// <summary>
				/// Converts a metric tonne reading to kilograms.
				/// </summary>
				public static Mass<T> FromTonnes
					(
						T number
					)
					=> new(number * T.CreateChecked(1000));
			}

		extension<T>(Mass<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// A mass whose kilogram reading is zero.
				/// </summary>
				public static Mass<T> Zero
					=> new(T.Zero);
			}
	}