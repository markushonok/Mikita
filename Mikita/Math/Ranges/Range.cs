namespace Mikita.Math.Ranges;

/// <summary>
/// An inclusive interval between a minimum and maximum value.
/// </summary>
public readonly record struct Range<T>
	(
		T Min,
		T Max
	);

public static class Range;