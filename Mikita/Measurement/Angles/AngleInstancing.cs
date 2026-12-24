using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// Creates angles from numeric readings in common angular units.
/// </summary>
public static class AngleInstancing
	{
		extension<T>(Angle)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Stores the numeric reading as an angle in radians.
				/// </summary>
				public static Angle<T> FromRadians
					(
						T number
					)
					=> new(number);

				/// <summary>
				/// Converts a degree reading to radians.
				/// </summary>
				public static Angle<T> FromDegrees(T number)
					=> new(number * (T.Pi / T.CreateChecked(180)));

				/// <summary>
				/// Converts a turn reading to radians, where one turn equals
				/// 2π radians.
				/// </summary>
				public static Angle<T> FromTurns(T number)
					=> new(number * T.CreateChecked(2) * T.Pi);
			}

		extension<T>(Angle<T>)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// An angle whose radian reading is zero.
				/// </summary>
				public static Angle<T> Zero
					=> new(T.Zero);
			}
	}