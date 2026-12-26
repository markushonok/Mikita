using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public static class AabbPoint
	{
		extension<T>(Aabb2D<T> aabb)
			where T: struct, INumber<T>
			{
				public Vector2D<T> Center()
					=> (aabb.Min + aabb.Max) / T.CreateChecked(2);
			}

		extension<T>(Aabb3D<T> aabb)
			where T: struct, INumber<T>
			{
				public Vector3D<T> Center()
					=> (aabb.Min + aabb.Max) / T.CreateChecked(2);

				/// <summary>
				/// Determines whether the box has zero extent on every axis.
				/// </summary>
				public bool IsPoint
					=> aabb.Min.X == aabb.Max.X
						&& aabb.Min.Y == aabb.Max.Y
						&& aabb.Min.Z == aabb.Max.Z;
			}
	}