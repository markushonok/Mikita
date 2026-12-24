namespace Mikita.Math.Vectors.Spatial;

/// <summary>
/// A three-dimensional vector with numeric components.
/// </summary>
public readonly record struct Vector3D<T>
	(
		T X,
		T Y,
		T Z
	)
	where T: struct;

public static class Vector3D;