using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public static class AabbPoint
	{
		public static Vector2D<T> Center<T>
			(
				this IAabb2D<T> aabb
			)
			where T: struct, INumber<T>
			=> (aabb.Min + aabb.Max) / T.CreateChecked(2);

		public static Vector3D<T> Center<T>
			(
				this IAabb3D<T> aabb
			)
			where T: struct, INumber<T>, IRootFunctions<T>
			=> (aabb.Min + aabb.Max) * T.CreateChecked(0.5);
	}