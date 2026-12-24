using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// Converts masses to numeric readings in other metric units.
/// </summary>
public static class MassConversion
	{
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