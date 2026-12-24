using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

/// <summary>
/// Provides ordering comparisons and inclusive range checks for speeds.
/// </summary>
public static class SpeedComparison
	{
		extension<T>(Range<Speed<T>> range)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="speed"/> lies between the
				/// inclusive bounds of <paramref name="range"/>.
				/// </summary>
				public bool Includes
					(
						Speed<T> speed
					)
					=> range.Min <= speed
						&& speed <= range.Max;
			}

		extension<T>(Speed<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// meter-per-second reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <
					(
						Speed<T> comparandum,
						Speed<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// or equal meter-per-second reading to
				/// <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <=
					(
						Speed<T> comparandum,
						Speed<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// meter-per-second reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >
					(
						Speed<T> comparandum,
						Speed<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// or equal meter-per-second reading to
				/// <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >=
					(
						Speed<T> comparandum,
						Speed<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}

		extension<T>(Speed<T> speed)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether the meter-per-second reading is zero.
				/// </summary>
				public bool IsZero
					=> speed == Speed<T>.Zero;

				/// <summary>
				/// Determines whether the meter-per-second reading is not zero.
				/// </summary>
				public bool IsNotZero
					=> speed != Speed<T>.Zero;
			}
	}