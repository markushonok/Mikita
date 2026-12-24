using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// Provides ordering comparisons and inclusive range checks for temperatures.
/// </summary>
public static class TemperatureComparison
	{
		extension<T>(Range<Temperature<T>> range)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="temperature"/> lies
				/// between the inclusive bounds of <paramref name="range"/>.
				/// </summary>
				/// <param name="temperature">The temperature to test.</param>
				/// <returns>
				/// <see langword="true"/> when the temperature is within the
				/// range, including both bounds.
				/// </returns>
				public bool Includes
					(
						Temperature<T> temperature
					)
					=> range.Min <= temperature
						&& temperature <= range.Max;
			}

		extension<T>(Temperature<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// Kelvin reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <
					(
						Temperature<T> comparandum,
						Temperature<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a lower
				/// or equal Kelvin reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator <=
					(
						Temperature<T> comparandum,
						Temperature<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// Kelvin reading than <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >
					(
						Temperature<T> comparandum,
						Temperature<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> has a higher
				/// or equal Kelvin reading to <paramref name="comparatum"/>.
				/// </summary>
				public static bool operator >=
					(
						Temperature<T> comparandum,
						Temperature<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}
	}