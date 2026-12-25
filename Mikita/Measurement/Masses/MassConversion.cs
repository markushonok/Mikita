using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// Converts masses to readings in other metric units and between numeric
/// types.
/// </summary>
public static class MassConversion
	{
		extension<T>(Mass<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a mass whose kilogram reading is the reading of
				/// <paramref name="mass"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Mass<T> From<TSource>
					(
						Mass<TSource> mass
					)
					where TSource: struct, INumber<TSource>
					=> Mass.FromKilograms
						(
							T.CreateChecked(mass.Kilograms)
						);
			}

		extension<T>(Mass<T> mass)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Returns the mass in grams; one kilogram equals 1000 grams.
				/// </summary>
				public T Grams
					=> mass.Kilograms * T.CreateChecked(1000);

				/// <summary>
				/// Returns the mass in metric tonnes; one tonne equals 1000
				/// kilograms.
				/// </summary>
				public T Tonnes
					=> mass.Kilograms / T.CreateChecked(1000);
			}
	}