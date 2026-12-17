using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public readonly record struct Aabb2D<T>
	(
		ValueVector2D<T> Min,
		ValueVector2D<T> Max
	)
	: IAabb2D<T>
	where T: struct, INumber<T>
	{
		IVector2D<T> IAabb2D<T>.Min => Min;

		IVector2D<T> IAabb2D<T>.Max => Max;
	}