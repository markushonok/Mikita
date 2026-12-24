using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Sizes;

public static class Size2DConversion
	{
		extension<T>(Size2D<T> size)
			where T: struct
			{
				public Vector2D<T> AsVector
					=> new(size.X, size.Y);
			}

		extension<T>(Size2D<T> size)
			where T: struct, IFloatingPoint<T>
			{
				public Size2D<int> ToInt
					=> Size.Of
						(
							T.ConvertToInteger<int>(size.X),
							T.ConvertToInteger<int>(size.Y)
						);
			}
	}