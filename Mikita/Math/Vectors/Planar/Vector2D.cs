namespace Mikita.Math.Vectors.Planar;

/// <summary>
/// A two-dimensional vector with numeric components.
/// </summary>
public readonly record struct Vector2D<T>
	(
		T X,
		T Y
	)
	where T: struct;