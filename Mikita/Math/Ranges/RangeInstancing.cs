using System.Numerics;

namespace Mikita.Math.Ranges;

/// <summary>
/// Creates ranges from values and their bounds.
/// </summary>
public static class RangeInstancing
	{
		extension<T>(T value)
			where T: IMinMaxValue<T>
			{
				/// <summary>
				/// The range containing every value of <typeparamref name="T"/>.
				/// </summary>
				public static Range<T> Range
					=> Range.Between(T.MinValue, T.MaxValue);
			}

		extension(Range)
			{
				/// <summary>
				/// Creates a range with the specified inclusive bounds.
				/// </summary>
				public static Range<T> Between<T>
					(
						T min,
						T max
					)
					=> new(min, max);

				/// <summary>
				/// Creates a range containing only <paramref name="position"/>.
				/// </summary>
				public static Range<T> Point<T>
					(
						T position
					)
					=> new(Min: position, Max: position);
			}
	}