using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// Creates lengths from numeric literals suffixed with km, m, cm, or mm.
/// </summary>
public static class LengthLiteral
	{
		extension<T>(T number)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Interprets the number as kilometers.
				/// </summary>
				/// <remarks>
				/// One kilometer equals 1000 meters.
				/// </remarks>
				public Length<T> km
					=> new(number * T.CreateChecked(1000));

				/// <summary>
				/// Interprets the number as meters.
				/// </summary>
				/// <remarks>
				/// The meter is the base unit of the length readings.
				/// </remarks>
				public Length<T> m
					=> new(number);

				/// <summary>
				/// Interprets the number as centimeters.
				/// </summary>
				/// <remarks>
				/// One centimeter equals one hundredth of a meter.
				/// </remarks>
				public Length<T> cm
					=> new(number / T.CreateChecked(100));

				/// <summary>
				/// Interprets the number as millimeters.
				/// </summary>
				/// <remarks>
				/// One millimeter equals one thousandth of a meter.
				/// </remarks>
				public Length<T> mm
					=> new(number / T.CreateChecked(1000));
			}
	}