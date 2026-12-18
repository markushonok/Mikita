using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;

namespace Mikita.Math.Vectors;

public static class ValueVector
	{
		public static ValueVector2D<T> PointingTo<T>
			(
				T x,
				T y
			)
			where T: struct
			=> new(x, y);

		public static ValueVector3D<T> PointingTo<T>
			(
				T x,
				T y,
				T z
			)
			where T: struct
			=> new(x, y, z);
	}