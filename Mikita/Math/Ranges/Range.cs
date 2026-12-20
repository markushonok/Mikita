namespace Mikita.Math.Ranges;

public readonly record struct Range<T>
	(
		T Min,
		T Max
	)
	: IRange<T>;

public static class Range;