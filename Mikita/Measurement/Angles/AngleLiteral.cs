using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// Creates angles from numeric literals suffixed with rad, deg, or turns.
/// </summary>
public static class AngleLiteral
	{
		extension<T>(T number)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Interprets the number as an angle in radians.
				/// </summary>
				public Angle<T> rad
					=> Angle.FromRadians(number);

				/// <summary>
				/// Interprets the number as an angle in degrees.
				/// </summary>
				public Angle<T> deg
					=> Angle.FromDegrees(number);

				/// <summary>
				/// Interprets the number as an angle in turns.
				/// </summary>
				public Angle<T> turns
					=> Angle.FromTurns(number);
			}
	}