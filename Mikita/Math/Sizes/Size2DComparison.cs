using System.Numerics;

namespace Mikita.Math.Sizes;

public static class Size2DComparison
	{
		extension<T>(Size2D<T> size)
			where T: struct, INumber<T>
			{
				public bool IsNotZero
					=> size != Size2D<T>.Zero;

				public bool IsZero
					=> size == Size2D<T>.Zero;
			}
	}