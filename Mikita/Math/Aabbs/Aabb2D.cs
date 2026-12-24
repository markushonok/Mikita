using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Aabbs;

/// <summary>
/// An axis-aligned two-dimensional bounding box.
/// </summary>
public readonly record struct Aabb2D<T>
	(
		Vector2D<T> Min,
		Vector2D<T> Max
	)
	where T: struct, INumber<T>;