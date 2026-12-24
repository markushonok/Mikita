using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Sizes;

public static class Size2DTrait
	{
		extension<T>(Size2D<T> size)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public T Diagonal
					=> size.AsVector.Length;
			}
	}