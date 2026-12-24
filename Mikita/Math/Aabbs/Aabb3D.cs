using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

/// <summary>
/// An axis-aligned three-dimensional bounding box.
/// </summary>
public readonly record struct Aabb3D<T>
	(
		Vector3D<T> Min,
		Vector3D<T> Max
	)
	where T: struct, INumber<T>;