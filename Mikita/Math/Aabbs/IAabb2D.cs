using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public interface IAabb2D<out T>
	where T: INumber<T>
	{
		IVector2D<T> Min { get; }

		IVector2D<T> Max { get; }
	}