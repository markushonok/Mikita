using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Vectors;

/// <summary>
/// Provides bounds checks for three-dimensional vectors.
/// </summary>
public static class VectorBoundary
	{
		extension<T>(Vector3D<T> target)
			where T: struct, INumber<T>
			{
				public bool IsOutside
					(
						Vector3D<T> min,
						Vector3D<T> max
					)
					=> !target.IsBetween(min, max);

				public bool IsBetween
					(
						Vector3D<T> min,
						Vector3D<T> max
					)
					=> target.X >= min.X && target.X <= max.X
						&& target.Y >= min.Y && target.Y <= max.Y
						&& target.Z >= min.Z && target.Z <= max.Z;
			}
	}