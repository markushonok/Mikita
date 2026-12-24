using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Motion.Accelerations;

/// <summary>
/// Provides ordering comparisons and inclusive range checks for
/// accelerations.
/// </summary>
public static class AccelerationComparison
	{
		extension<T>(Range<Acceleration<T>> range)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="acceleration"/> lies
				/// between the inclusive bounds of <paramref name="range"/>.
				/// </summary>
				public bool Includes
					(
						Acceleration<T> acceleration
					)
					=> range.Min <= acceleration
						&& acceleration <= range.Max;
			}

		extension<T>(Acceleration<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// meter-per-second-squared reading than
				/// <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <
					(
						Acceleration<T> comparandum,
						Acceleration<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// or equal reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <=
					(
						Acceleration<T> comparandum,
						Acceleration<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// meter-per-second-squared reading than
				/// <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >
					(
						Acceleration<T> comparandum,
						Acceleration<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// or equal reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >=
					(
						Acceleration<T> comparandum,
						Acceleration<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}

		extension<T>(Acceleration<T> acceleration)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether the reading is zero.
				/// </summary>
				public bool IsZero
					=> acceleration == Acceleration<T>.Zero;

				/// <summary>
				/// Determines whether the reading is not zero.
				/// </summary>
				public bool IsNotZero
					=> acceleration != Acceleration<T>.Zero;
			}
	}