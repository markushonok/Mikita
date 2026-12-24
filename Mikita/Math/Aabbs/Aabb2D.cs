using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public readonly record struct Aabb2D<T>
	(
		Vector2D<T> Min,
		Vector2D<T> Max
	)
	: IAabb2D<T>
	where T: struct, INumber<T>;