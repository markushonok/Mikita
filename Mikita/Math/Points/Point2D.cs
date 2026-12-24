namespace Mikita.Math.Points;

/// <summary>
/// A point with two numeric coordinates.
/// </summary>
public readonly record struct Point2D<T>
	(
		T X,
		T Y
	)
	where T: struct;

public static class Point2D;