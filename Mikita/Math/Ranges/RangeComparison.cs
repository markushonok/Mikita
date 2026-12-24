using System.Numerics;

namespace Mikita.Math.Ranges;

/// <summary>
/// Provides inclusive membership checks for ranges.
/// </summary>
public static class RangeComparison
	{
		extension<T>(Range<T> range)
			where T: INumber<T>
			{
				/// <summary>
				/// Determines whether <paramref name="value"/> lies between the
				/// inclusive bounds of <paramref name="range"/>.
				/// </summary>
				public bool Includes(T value)
					=> range.Min <= value && value <= range.Max;
			}
	}