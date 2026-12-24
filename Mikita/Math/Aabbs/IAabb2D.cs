using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public interface IAabb2D<T>
	where T: struct, INumber<T>
	{
		Vector2D<T> Min { get; }

		Vector2D<T> Max { get; }
	}