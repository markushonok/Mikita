namespace Mikita.Math.Vectors.Planar;

public static class ValueVector2DInstancing
	{
		extension<T>(ValueVector2D<T>)
			where T: struct
			{
				public static ValueVector2D<T> Zero
					=> ValueVector.PointingTo<T>
						(
							default,
							default
						);
			}
	}