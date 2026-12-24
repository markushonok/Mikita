using System.Numerics;

namespace Mikita.Math.Vectors.Planar;

public static class Vector2DInstancing
	{
		extension<T>(Vector2D<T>)
			where T: struct, INumber<T>
			{
				public static Vector2D<T> Zero
					=> Vector.PointingTo(x: T.Zero, y: T.Zero);
			}
	}