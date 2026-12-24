using System.Numerics;

namespace Mikita.Math.Sizes;

public static class SizeInstancing
	{
		extension(Size)
			{
				public static Size2D<T> Of<T>(T x, T y)
					where T: struct
					=> new(x, y);
			}

		extension(Size2D)
			{
				public static Size2D<T> Of<T>(T width)
					where T: struct
					=> new(X: width, Y: width);
			}

		extension<T>(Size2D<T>)
			where T: struct, INumber<T>
			{
				public static Size2D<T> Zero
					=> new(X: T.Zero, Y: T.Zero);
			}
	}