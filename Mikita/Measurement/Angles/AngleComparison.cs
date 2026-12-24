using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// Provides ordering comparisons and inclusive range checks for angles.
/// </summary>
public static class AngleComparison
	{
		extension<T>(Range<Angle<T>> range)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Determines whether <paramref name="angle"/> lies between the
				/// inclusive bounds of <paramref name="range"/>.
				/// </summary>
				/// <param name="angle">The angle to test.</param>
				/// <returns>
				/// <see langword="true"/> when the angle is within the range,
				/// including both bounds.
				/// </returns>
				public bool Includes
					(
						Angle<T> angle
					)
					=> range.Min <= angle
						&& angle <= range.Max;
			}

		extension<T>(Angle<T>)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// radian reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <
					(
						Angle<T> comparandum,
						Angle<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// or equal radian reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <=
					(
						Angle<T> comparandum,
						Angle<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// radian reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >
					(
						Angle<T> comparandum,
						Angle<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// or equal radian reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >=
					(
						Angle<T> comparandum,
						Angle<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}

		extension<T>(Angle<T> angle)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				/// <summary>
				/// Determines whether the radian reading is zero.
				/// </summary>
				public bool IsZero
					=> angle == Angle<T>.Zero;

				/// <summary>
				/// Determines whether the radian reading is not zero.
				/// </summary>
				public bool IsNotZero
					=> angle != Angle<T>.Zero;
			}
	}