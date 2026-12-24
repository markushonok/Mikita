using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// Provides ordering comparisons and inclusive range checks for lengths.
/// </summary>
public static class LengthComparison
	{
		extension<T>(Range<Length<T>> range)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="length"/> lies between the
				/// inclusive bounds of <paramref name="range"/>.
				/// </summary>
				/// <param name="length">The length to test.</param>
				/// <returns>
				/// <see langword="true"/> when the length is within the range,
				/// including both bounds.
				/// </returns>
				public bool Includes
					(
						Length<T> length
					)
					=> range.Min <= length
						&& length <= range.Max;
			}

		extension<T>(Length<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// meter reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <
					(
						Length<T> comparandum,
						Length<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// or equal meter reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <=
					(
						Length<T> comparandum,
						Length<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// meter reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >
					(
						Length<T> comparandum,
						Length<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// or equal meter reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >=
					(
						Length<T> comparandum,
						Length<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}

		extension<T>(Length<T> length)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether the meter reading is zero.
				/// </summary>
				public bool IsZero
					=> length == Length<T>.Zero;

				/// <summary>
				/// Determines whether the meter reading is not zero.
				/// </summary>
				public bool IsNotZero
					=> length != Length<T>.Zero;
			}
	}