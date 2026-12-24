using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// Provides ordering comparisons and inclusive range checks for masses.
/// </summary>
public static class MassComparison
	{
		extension<T>(Range<Mass<T>> range)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="mass"/> lies between the
				/// inclusive bounds of <paramref name="range"/>.
				/// </summary>
				/// <param name="mass">The mass to test.</param>
				/// <returns>
				/// <see langword="true"/> when the mass is within the range,
				/// including both bounds.
				/// </returns>
				public bool Includes
					(
						Mass<T> mass
					)
					=> range.Min <= mass
						&& mass <= range.Max;
			}

		extension<T>(Mass<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// kilogram reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <
					(
						Mass<T> comparandum,
						Mass<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// or equal kilogram reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <=
					(
						Mass<T> comparandum,
						Mass<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// kilogram reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >
					(
						Mass<T> comparandum,
						Mass<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// or equal kilogram reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >=
					(
						Mass<T> comparandum,
						Mass<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}

		extension<T>(Mass<T> mass)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether the kilogram reading is zero.
				/// </summary>
				public bool IsZero
					=> mass == Mass<T>.Zero;

				/// <summary>
				/// Determines whether the kilogram reading is not zero.
				/// </summary>
				public bool IsNotZero
					=> mass != Mass<T>.Zero;
			}
	}