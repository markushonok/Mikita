using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// Converts angles to numeric readings in other angular units.
/// </summary>
public static class AngleConversion
	{
		extension<T>(Angle<T> angle)
			where T:
				struct,
				INumber<T>,
				IFloatingPointConstants<T>
			{
				/// <summary>
				/// Returns the angle in degrees, where a full turn is 360
				/// degrees.
				/// </summary>
				public T Degrees
					=> angle.InRadians * (T.CreateChecked(180) / T.Pi);

				/// <summary>
				/// Returns the angle in turns, where one turn equals
				/// 2π radians.
				/// </summary>
				public T Turns
					=> angle.InRadians / (T.CreateChecked(2) * T.Pi);
			}
	}