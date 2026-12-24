namespace Mikita.Math.Sizes;

/// <summary>
/// A two-dimensional extent with numeric coordinates.
/// </summary>
public readonly record struct Size2D<T>
	(
		T X,
		T Y
	)
	where T: struct;

public static class Size2D;