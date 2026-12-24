using System.Numerics;

namespace Mikita.Math.Sizes;

public static class SizeMath
	{
		extension<T>(Size) where T: struct, INumber<T>
			{
				public static Size2D<T> IntersectionOf
					(
						Size2D<T> a,
						Size2D<T> b
					)
					=> Size.Of
						(
							T.Min(a.X, b.X),
							T.Min(a.Y, b.Y)
						);
			}
	}