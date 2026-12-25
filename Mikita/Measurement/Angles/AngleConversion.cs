using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// Converts angles to readings in other angular units and between numeric
/// types.
/// </summary>
public static class AngleConversion
	{
		extension<T>(Angle<T>)
			where T:
				struct,
				INumber<T>,
				IFloatingPointConstants<T>
			{
				/// <summary>
				/// Creates an angle whose radian reading is the reading of
				/// <paramref name="angle"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Angle<T> From<TSource>
					(
						Angle<TSource> angle
					)
					where TSource:
						struct,
						INumber<TSource>,
						IFloatingPointConstants<TSource>
					=> Angle.FromRadians
						(
							T.CreateChecked(angle.InRadians)
						);
			}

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