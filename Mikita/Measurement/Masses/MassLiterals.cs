using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// Creates masses from numeric literals suffixed with t, kg, or g.
/// </summary>
public static class MassLiterals
	{
		extension<T>(T number) where T : struct, INumber<T>
			{
				/// <summary>
				/// Interprets the number as metric tonnes.
				/// </summary>
				/// <remarks>
				/// One metric tonne equals 1000 kilograms.
				/// </remarks>
				public Mass<T> t
					=> new(Kilograms: number * T.CreateChecked(1000));

				/// <summary>
				/// Interprets the number as kilograms.
				/// </summary>
				/// <remarks>
				/// The kilogram is the base unit of the mass readings.
				/// </remarks>
				public Mass<T> kg
					=> new(Kilograms: number);

				/// <summary>
				/// Interprets the number as grams.
				/// </summary>
				/// <remarks>
				/// One gram equals one thousandth of a kilogram.
				/// </remarks>
				public Mass<T> g
					=> new(Kilograms: number / T.CreateChecked(1000));
			}
	}